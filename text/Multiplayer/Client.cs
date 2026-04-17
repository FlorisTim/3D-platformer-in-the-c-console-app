using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using text;
using text.Multiplayer;

namespace online
{
    internal class Client
    {
        static List<string> Received = new List<string>();

        static TcpClient client = new TcpClient();
        static Stream stream;
        static byte[] byteArray = new byte[4096];
        static string read = "";

        public static int Id = -1;

        public static bool IsConnected = false;
        public static int ConnectToPort = 4990;

        public static void JoinIPAndPort(string join)
        {
            if (join.Contains(':'))
            {
                ConnectToPort = int.Parse(join.Split(':')[1], Program.ci);
            }
            Join(IPAddress.Parse(join.Split(':')[0]));
        }

        public static void Join(IPAddress ip)
        {
            try
            {
                client.Connect(ip, ConnectToPort);
            }
            catch
            {
                Console.WriteLine("Couldn't connect");
                return;
            }
            IsConnected = true;
            Console.WriteLine("Client connected");

            stream = client.GetStream();

            new Thread(() =>
            {
                while (IsConnected)
                {
                    try
                    {
                        int r = stream.Read(byteArray, 0, byteArray.Length);
                        read = DecodeToString(byteArray, r);
                        Received.AddRange(read.Split("\r\n"));
                        read = "";
                        if (Id == -1)
                        {
                            string setid = Receive();
                            if (setid.Contains("Id"))
                            {
                                Id = int.Parse(setid.Split(':')[1], Program.ci);
                                Console.WriteLine($"set id to {Id}");
                                Thread.Sleep(8000);
                            }

                        }
                    } catch
                    {
                        GameManagement.BootPlayer();
                    }
                }

            }).Start();


        }
        public static void Disconnect()
        {
            if (IsConnected)
            {
                IsConnected = false;
                client.Dispose();
            }
        }
        public static void Send(string msg)
        {
            if (IsConnected)
            {
                //Console.WriteLine($"sent {msg}");
                stream.Write(EncodeFromString($"{msg}\r\n"));
            }

        }
        public static string Receive()
        {
            if (IsConnected)
            {
                if (Received.Count > 0)
                {
                    string output = Received[0];
                    Received.RemoveAt(0);
                    return (output);
                }
                return "";
            }
            return ("Not Connected!");
        }

        static string DecodeToString(byte[] input, int count)
        {
            return Encoding.UTF8.GetString(input, 0, count);
        }
        static byte[] EncodeFromString(string input)
        {
            return Encoding.UTF8.GetBytes(input);
        }
    }
}
