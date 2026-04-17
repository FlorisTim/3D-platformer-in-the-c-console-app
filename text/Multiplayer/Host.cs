using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using text.Multiplayer;

namespace online
{
    internal class Host
    {
        static TcpListener host;

        public static bool IsConnected = false;
        public static int ConnectToPort = 4990;

        public static Dictionary<int, TcpClient> ClientsId = new Dictionary<int, TcpClient>();
        public static List<string> Received = new List<string>();

        static int LatestID = 0;
        public static void Disconnect()
        {
            IsConnected = false;
        }
        public static IPAddress GetIP()
        {
            IPAddress[] ips = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
            foreach (IPAddress ip in ips)
            {
                if (!ip.ToString().Contains(":"))
                {
                    return ip;
                }
            }
            return null;
        }

        public static string HostAndJoin(int port)
        {
            
            ConnectToPort = port;
            Start();
            Console.WriteLine($"Hosted on {IpToText()}");
            Client.JoinIPAndPort($"127.0.0.1:{port}");
            string output = IpToText();
            return output;

        }
        public static void HostAndJoinLocally(int port)
        {
            ConnectToPort = port;
            Start(true);
            Client.JoinIPAndPort($"127.0.0.1:{port}");
        }
        public static void Start(bool localOnly = false)
        {
            
            ClientsId = new Dictionary<int, TcpClient>();
            LatestID = 0;
            host = new TcpListener(localOnly ? IPAddress.Loopback : IPAddress.Any, ConnectToPort);
            host.Start();
            GameManagement.StartedHosting();
            IsConnected = true;

            new Thread(() =>
            {
                while (IsConnected)
                {
                    TcpClient newClient = host.AcceptTcpClient();

                    LatestID++;
                    ClientsId.Add(LatestID, newClient);
                    new Thread(() => { HandleClient(newClient, LatestID); }).Start();
                }

                host.Stop();
            }).Start();


        }

        public static void HandleClient(TcpClient client, int id)
        {
            Stream stream = client.GetStream();

            SendThis($"Id:{id}");
            Thread.Sleep(1000);
            bool handle = true;
            while (handle)
            {
                try
                {
                    byte[] buffer = new byte[4096];
                    stream.Read(buffer, 0, buffer.Length);
                    string output = DecodeToString(buffer);
                    if (output != null)
                    {
                        Received.AddRange(output.Split("\r\n"));
                    }
                }
                catch
                {
                    Console.WriteLine($"Client {id} disconnected!");
                    ClientsId.Remove(id);
                    handle = false;
                }

            }

            void SendThis(string msg)
            {
                stream.Write(EncodeFromString($"{msg}\r\n"));
            }
        }

        public static void Send(string msg, int clientid)
        {
            try
            {
                //Console.WriteLine($"sent {msg}");
                Stream stream = ClientsId[clientid].GetStream();
                stream.Write(EncodeFromString($"{msg}\r\n"));
            } catch(Exception e)
            {
                
            }
        }

        public static string Receive()
        {
            try
            {
                if (Received.Count > 0)
                {
                    while (Received[0] == null ? false : Received[0].Length < 4)
                    {
                        Received.RemoveAt(0);
                    }
                    if (Received.Count > 0)
                    {
                        string output = Received[0];
                        Received.RemoveAt(0);
                        return output;
                    }
                }
                
            } catch (Exception e) 
            {
                
            }
            return "";
        }

        public static void SendtoAllExcept(string msg, int exception)
        {
            foreach (KeyValuePair<int,TcpClient> c in ClientsId.ToArray())
            {
                if (c.Key != exception)
                {
                    Send(msg, c.Key);
                }
            }
        }
        static string DecodeToString(byte[] input)
        {
            return Encoding.UTF8.GetString(input);
        }
        static byte[] EncodeFromString(string input)
        {
            return Encoding.UTF8.GetBytes(input);
        }
        static public string IpToText()
        {
            IPAddress ip = Host.GetIP();
            Console.WriteLine(ip.ToString());
            return $"{ByteToText(ip.GetAddressBytes()[2])}Z{ByteToText(ip.GetAddressBytes()[3])}";
        }
        static public string ByteToText(byte a)
        {
            byte current = a;
            string output = "";
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXY";

            while (current > 25)
            {
                output += 'Y';
                current -= 25;
            }
            if (current > 0)
            {
                output += alphabet[current - 1];
            }
            return output;
        }

        static public byte TextToByte(string text)
        {
            int selected = 0;
            int output = 0;
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXY";
            while (text[selected] == 'Y')
            {
                output += 25;
                selected++;
            }
            if (text.Length > 0)
            {
                output += alphabet.IndexOf(text[selected]);
            }
            return (byte)(output+1);
        }

        static public IPAddress TextToIp(string text)
        {
            string[] strings = text.Split('Z');
            byte[] address = GetIP().GetAddressBytes();
            address[2] = TextToByte(strings[0]);
            address[3] = TextToByte(strings[1]);
            return new IPAddress(address);
        }
    }
}
