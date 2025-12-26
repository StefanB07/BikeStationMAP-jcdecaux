using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace NotificationsProducer
{
    internal class Program
    {
        // STOMP over TCP (ActiveMQ listens on 61613 for stomp)
        private const string Host = "localhost";
        private const int Port = 61613;
        private static readonly string[] Topics = { "meteo.alerts", "pollution.air" };
        private static readonly Random Rng = new Random();
        private static TcpClient _client;
        private static NetworkStream _stream;
        private static bool _stop;

        static void Main(string[] args)
        {
            Console.WriteLine("Fake Notifications Producer starting (raw STOMP)...");
            Console.WriteLine("Press Ctrl+C to stop.");

            try
            {
                _client = new TcpClient();
                _client.Connect(Host, Port);
                _stream = _client.GetStream();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cannot connect to STOMP port 61613: " + ex.Message);
                return;
            }

            if (!SendConnect())
            {
                Console.WriteLine("STOMP CONNECT failed.");
                return;
            }

            Console.CancelKeyPress += (s, e) => { e.Cancel = true; _stop = true; Console.WriteLine("Stopping..."); };

            while (!_stop)
            {
                try
                {
                    string topic = Topics[Rng.Next(Topics.Length)];
                    var evt = GenerateEvent(topic);
                    string body = JsonSerializer.Serialize(evt);
                    SendMessage(topic, body, "application/json");
                    Console.WriteLine($"Sent {evt.type} ({evt.severity}) to {topic}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Send error: " + ex.Message);
                }
                Thread.Sleep(3000);
            }

            TrySendDisconnect();
            _stream?.Dispose();
            _client?.Close();
            Console.WriteLine("Producer terminated.");
        }

        private static bool SendConnect()
        {
            string frame = "CONNECT\naccept-version:1.1\nhost:" + Host + "\n\n\0";
            try
            {
                WriteFrame(frame);
                if (_stream.DataAvailable)
                {
                    var resp = ReadIncoming(1000);
                    if (resp.Contains("CONNECTED")) return true;
                    Console.WriteLine("Broker response: " + Truncate(resp, 120));
                    return resp.Contains("CONNECTED");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("CONNECT send failed: " + ex.Message);
                return false;
            }
        }

        private static void TrySendDisconnect()
        {
            try { WriteFrame("DISCONNECT\n\n\0"); } catch { }
        }


        // stomp frame ex:
//        SEND
//destination:/topic/meteo.alerts
//content-type:application/json
//content-length:234

//{"id":"abc-123-456","topic":"meteo.alerts","type":"RAIN_WARNING","severity":"orange","timestampUtc":"2025-11-26T15:30:00Z","payload":{"probability":0.75,"expected_mm_rain":8.3,"wind_kmh":45}}
//\0
        private static void SendMessage(string topic, string body, string contentType)
        {
            byte[] payload = Encoding.UTF8.GetBytes(body);
            string header = "SEND\n" +
                            "destination:/topic/" + topic + "\n" +
                            "content-type:" + contentType + "\n" +
                            "content-length:" + payload.Length + "\n\n";
            byte[] headBytes = Encoding.UTF8.GetBytes(header);
            _stream.Write(headBytes, 0, headBytes.Length);
            _stream.Write(payload, 0, payload.Length);
            _stream.WriteByte(0);
        }

        private static void WriteFrame(string frame)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(frame);
            _stream.Write(bytes, 0, bytes.Length);
        }

        private static string ReadIncoming(int timeoutMs)
        {
            var sb = new StringBuilder();
            var start = DateTime.UtcNow;
            var buffer = new byte[1024];
            while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
            {
                if (_stream.DataAvailable)
                {
                    int read = _stream.Read(buffer, 0, buffer.Length);
                    if (read <= 0) break;
                    sb.Append(Encoding.UTF8.GetString(buffer, 0, read));
                    if (sb.ToString().Contains("\0")) break;
                }
                else Thread.Sleep(50);
            }
            return sb.ToString();
        }

        private static string Truncate(string s, int max) => s.Length <= max ? s : s.Substring(0, max) + "...";
        static NotificationEvent GenerateEvent(string topic)
        {
            if (topic == "meteo.alerts")
            {
                var kinds = new[] { "RAIN_WARNING", "WIND_ALERT", "HEAT_WATCH" };
                var k = kinds[Rng.Next(kinds.Length)];
                return new NotificationEvent
                {
                    id = Guid.NewGuid().ToString(),
                    topic = topic,
                    type = k,
                    severity = RandomSeverity(),
                    timestampUtc = DateTime.UtcNow.ToString("o"),
                    payload = new
                    {
                        probability = Math.Round(Rng.NextDouble(), 2),
                        expected_mm_rain = Math.Round(Rng.NextDouble() * 12, 1),
                        wind_kmh = Rng.Next(5, 70)
                    }
                };
            }
            return new NotificationEvent
            {
                id = Guid.NewGuid().ToString(),
                topic = topic,
                type = "AIR_QUALITY",
                severity = RandomSeverity(),
                timestampUtc = DateTime.UtcNow.ToString("o"),
                payload = new
                {
                    aqi = Rng.Next(10, 180),
                    pm25 = Math.Round(Rng.NextDouble() * 55, 1),
                    pm10 = Math.Round(Rng.NextDouble() * 90, 1)
                }
            };
        }

        static string RandomSeverity()
        {
            int v = Rng.Next(100);
            if (v < 60) return "green";
            if (v < 85) return "orange";
            return "red";
        }
    }

    internal class NotificationEvent
    {
        public string id { get; set; }
        public string topic { get; set; }
        public string type { get; set; }
        public string severity { get; set; }
        public string timestampUtc { get; set; }
        public object payload { get; set; }
    }
}