using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FanControl.Plugins;
using HidLibrary;

namespace FanControl.TemperatureSensorHidPlugin
{
    public class HidTemperatureSensor : IPluginSensor, IDisposable
    {
        private const int OD_VID = 0x0483;
        private const int OD_IOT_PID = 0xA26A;
        private const string EXPECTED_MANUFACTURER = "Open Development";
        // Firmware generations use different product prefixes for the same HID protocol.
        private static readonly Regex ODTEMP_PRODUCT_REGEX = new Regex(
            @"^(?:UNITX ODTEMP-1|UNITX USB|IOT) (\S+)(?: HID)?$", RegexOptions.Compiled);

        private const byte HID_DATA_REPORT_ID = 1;

        private readonly string _devicePath;
        private HidDevice _device;
        private float? _temperature;
        private bool _isConnected;
        private bool _isDisposed;
        private readonly object _lock = new object();
        private DateTime _lastDataTime;

        public HidTemperatureSensor(HidDevice device)
        {
            _device = device;
            _devicePath = device.DevicePath;
            Id = $"HID_Temp_OD_{_devicePath.GetHashCode():X8}";
            Name = "ODTEMP-1";
            _lastDataTime = DateTime.Now;
        }

        public string Id { get; }
        public string Name { get; private set; }
        public float? Value => _temperature;

        public bool TryConnect()
        {
            lock (_lock)
            {
                if (_device == null)
                    return false;

                _device.OpenDevice(DeviceMode.Overlapped, DeviceMode.Overlapped, ShareMode.ShareRead | ShareMode.ShareWrite);

                if (!_device.IsOpen)
                    return false;

                byte[] data;
                string manufacturer = _device.ReadManufacturer(out data) ? Encoding.Unicode.GetString(data).TrimEnd('\0') : "";
                string product = _device.ReadProduct(out data) ? Encoding.Unicode.GetString(data).TrimEnd('\0') : "";
                string serial = _device.ReadSerialNumber(out data) ? Encoding.Unicode.GetString(data).TrimEnd('\0') : "";

                if (manufacturer != EXPECTED_MANUFACTURER)
                {
                    _device.CloseDevice();
                    return false;
                }

                var match = ODTEMP_PRODUCT_REGEX.Match(product);
                if (!match.Success)
                {
                    _device.CloseDevice();
                    return false;
                }

                string deviceType = match.Groups[1].Value;
                Name = string.IsNullOrEmpty(serial)
                    ? $"ODTEMP-1 {deviceType}"
                    : $"ODTEMP-1 {deviceType} [{serial}]";

                _isConnected = true;
                _lastDataTime = DateTime.Now;
                _device.Read(OnDataReceived);

                return true;
            }
        }

        private void OnDataReceived(HidDeviceData data)
        {
            if (_isDisposed)
                return;

            if (data.Status == HidDeviceData.ReadStatus.Success && data.Data?.Length > 0)
            {
                if (data.Data[0] == HID_DATA_REPORT_ID && data.Data.Length >= 3)
                {
                    short rawValue = unchecked((short)(data.Data[1] | (data.Data[2] << 8)));
                    lock (_lock)
                    {
                        // Firmware uses INT16_MIN when no measurement is available.
                        _temperature = rawValue == short.MinValue ? (float?)null : rawValue / 100.0f;
                    }
                }
                _lastDataTime = DateTime.Now;
            }

            if (_isConnected && _device != null && _device.IsOpen)
            {
                _device.Read(OnDataReceived);
            }
        }

        public void Update()
        {
            if (!_isConnected || _device == null || !_device.IsOpen)
                return;

            if ((DateTime.Now - _lastDataTime).TotalSeconds > 30)
            {
                TryReconnect();
            }
        }

        private bool TryReconnect()
        {
            lock (_lock)
            {
                if (_device != null)
                {
                    try { _device.CloseDevice(); } catch { }
                    try { _device.Dispose(); } catch { }
                }

                _device = HidDevices.Enumerate(OD_VID, OD_IOT_PID)
                    .FirstOrDefault(d => d.DevicePath == _devicePath);

                if (_device == null)
                {
                    _isConnected = false;
                    return false;
                }

                _lastDataTime = DateTime.Now;
                return TryConnect();
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _isConnected = false;

            lock (_lock)
            {
                if (_device != null)
                {
                    try { _device.CloseDevice(); } catch { }
                    try { _device.Dispose(); } catch { }
                    _device = null;
                }
            }
        }

        public static HidDevice[] GetAvailableDevices()
        {
            return HidDevices.Enumerate(OD_VID, OD_IOT_PID).ToArray();
        }
    }
}
