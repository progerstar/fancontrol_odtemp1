using System.Collections.Generic;
using System.Linq;
using FanControl.Plugins;

namespace FanControl.TemperatureSensorHidPlugin
{
    public class TemperatureSensorHidPlugin : IPlugin2
    {
        private List<HidTemperatureSensor> _sensors = new List<HidTemperatureSensor>();

        public TemperatureSensorHidPlugin(IPluginLogger logger, IPluginDialog dialog)
        {
        }

        public string Name => "ODTEMP-1";

        public void Initialize()
        {
        }

        public void Load(IPluginSensorsContainer container)
        {
            var devices = HidTemperatureSensor.GetAvailableDevices();

            foreach (var device in devices)
            {
                var sensor = new HidTemperatureSensor(device);
                if (sensor.TryConnect())
                {
                    _sensors.Add(sensor);
                    container.TempSensors.Add(sensor);
                }
                else
                {
                    sensor.Dispose();
                }
            }
        }

        public void Update()
        {
            foreach (var sensor in _sensors.ToList())
            {
                sensor.Update();
            }
        }

        public void Close()
        {
            foreach (var sensor in _sensors)
            {
                sensor.Dispose();
            }
            _sensors.Clear();
        }
    }
}
