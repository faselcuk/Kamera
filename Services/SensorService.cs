using Kamera.Models;
using System;
using System.Collections.ObjectModel;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Kamera.Services
{
    public interface ISensorService
    {
        Task<bool> ConnectSensorAsync(Sensor sensor);
        Task<bool> DisconnectSensorAsync(Sensor sensor);
        Task<ObservableCollection<Sensor>> DiscoverSensorsAsync();
        Task<bool> TestConnectionAsync(string ipAddress, int port);
    }

    public class SensorService : ISensorService
    {
        public async Task<bool> ConnectSensorAsync(Sensor sensor)
        {
            try
            {
                sensor.LastConnectedTime = DateTime.Now;
                sensor.IsConnected = true;
                await Task.Delay(500); // Simulated connection time
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DisconnectSensorAsync(Sensor sensor)
        {
            try
            {
                sensor.IsConnected = false;
                await Task.Delay(200);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Disconnection Error: {ex.Message}");
                return false;
            }
        }

        public async Task<ObservableCollection<Sensor>> DiscoverSensorsAsync()
        {
            var sensors = new ObservableCollection<Sensor>();
            
            try
            {
                // Simulated sensor discovery
                await Task.Delay(1000);
                
                sensors.Add(new Sensor
                {
                    DeviceName = "Sensor-001",
                    Model = "IV2-P",
                    SensorAmpModel = "IV2-AMP",
                    MacAddress = "00:1A:2B:3C:4D:5E",
                    IpAddress = "192.168.0.10",
                    SubnetMask = "255.255.255.0",
                    DefaultGateway = "192.168.0.1",
                    ConnectionType = ConnectionType.Network
                });

                sensors.Add(new Sensor
                {
                    DeviceName = "Sensor-002",
                    Model = "IV2-P",
                    SensorAmpModel = "IV2-AMP",
                    MacAddress = "00:1A:2B:3C:4D:5F",
                    IpAddress = "192.168.0.11",
                    SubnetMask = "255.255.255.0",
                    DefaultGateway = "192.168.0.1",
                    ConnectionType = ConnectionType.Network
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Discovery Error: {ex.Message}");
            }

            return sensors;
        }

        public async Task<bool> TestConnectionAsync(string ipAddress, int port)
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = await ping.SendPingAsync(ipAddress, 3000);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ping Error: {ex.Message}");
                return false;
            }
        }
    }
}