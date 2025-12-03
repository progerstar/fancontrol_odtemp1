# FanControl.TemperatureSensorHidPlugin

[English](#english) | [Русский](#русский)

---

## English

FanControl plugin for Open Development ODTEMP-1 USB HID temperature sensors.

### Quick Start

1. Download [FanControl (net_4_8 version)](https://github.com/Rem0o/FanControl.Releases/releases)
2. Download `FanControl.TemperatureSensorHidPlugin.dll` from Releases
3. In FanControl: **Settings → Plugins → Install plugin** → select the `.dll` file
4. Connect the ODTEMP-1 sensor via USB
5. Restart FanControl
6. Open **Graph** or **Sensors** — the sensor will appear in the list with temperature readings

### Features

- Automatic detection of ODTEMP-1 HID devices
- Real-time temperature monitoring
- Automatic reconnection on disconnect

### Supported Devices

| Parameter | Value |
|-----------|-------|
| Vendor ID | 0x0483 |
| Product ID | 0xA26A |
| Manufacturer | Open Development |
| Product | IOT * (where * is device type) |


### Building from Source

#### Prerequisites

- Visual Studio 2019+ with .NET Framework 4.8
- `FanControl.Plugins.dll` from [FanControl releases](https://github.com/Rem0o/FanControl.Releases/releases) (place in `dll/` folder)

#### Build

```bash
dotnet restore
dotnet build -c Release
```

Output: `bin/Release/net48/FanControl.TemperatureSensorHidPlugin.dll`

### HID Protocol

| Report ID | Description | Format |
|-----------|-------------|--------|
| 1 | Temperature data | `[ID][LowByte][HighByte]` - value / 100.0 = °C |
| 2 | Sensor state change | `[ID][StateCode]` |
| 3 | Firmware version | `[ID][Length][String...]` |
| 4 | Custom commands | `[ID][Cmd][Payload...]` |


### Dependencies

- FanControl.Plugins (required for build, place in `dll/` folder)
- HidLibrary 3.3.40 (NuGet, auto-installed and embedded into plugin)
- .NET Framework 4.8

---

## Русский

Плагин FanControl для USB HID термодатчиков Open Development ODTEMP-1.

### Быстрый старт

1. Скачайте [FanControl (версия net_4_8)](https://github.com/Rem0o/FanControl.Releases/releases)
2. Скачайте `FanControl.TemperatureSensorHidPlugin.dll` из Releases
3. В FanControl: **Settings → Plugins → Install plugin** → выберите `.dll` файл
4. Подключите датчик ODTEMP-1 по USB
5. Перезапустите FanControl
6. Откройте **Graph** или **Sensors** — датчик появится в списке с показаниями температуры

### Возможности

- Автоматическое обнаружение устройств ODTEMP-1
- Мониторинг температуры в реальном времени
- Автоматическое переподключение при отключении
- Поддержка нескольких датчиков

### Поддерживаемые устройства

| Параметр | Значение |
|----------|----------|
| Vendor ID | 0x0483 |
| Product ID | 0xA26A |
| Производитель | Open Development |
| Продукт | IOT * (где * - тип устройства) |

### Сборка из исходников

#### Требования

- Visual Studio 2019+ с .NET Framework 4.8
- `FanControl.Plugins.dll` из [релизов FanControl](https://github.com/Rem0o/FanControl.Releases/releases) (поместить в папку `dll/`)

#### Сборка

```bash
dotnet restore
dotnet build -c Release
```

Результат: `bin/Release/net48/FanControl.TemperatureSensorHidPlugin.dll`

### HID протокол

| Report ID | Описание | Формат |
|-----------|----------|--------|
| 1 | Данные температуры | `[ID][МлБайт][СтБайт]` - значение / 100.0 = °C |
| 2 | Изменение состояния | `[ID][КодСостояния]` |
| 3 | Версия прошивки | `[ID][Длина][Строка...]` |
| 4 | Команды | `[ID][Cmd][Payload...]` |

**Пример данных:**
```
[0x01, 0x64, 0x09] → (0x0964 = 2404) / 100 = 24.04°C
```

### Устранение неполадок

**Датчик не обнаружен:**
- Проверьте подключение USB
- Убедитесь, что устройство видно в диспетчере устройств (VID 0483, PID A26A)
- Проверьте, что производитель = "Open Development"

**Плагин не загружается:**
- Проверьте установку .NET Framework 4.8
- Убедитесь, что используете версию FanControl net_4_8

### Зависимости

- FanControl.Plugins (для сборки, поместить в папку `dll/`)
- HidLibrary 3.3.40 (NuGet, устанавливается автоматически и встраивается в плагин)
- .NET Framework 4.8

---

## License

Free for use and modification.

## Links

- [FanControl](https://github.com/Rem0o/FanControl.Releases)
- [Open Development](https://open-dev.ru)
- [UnitX](https://unitx.pro)
