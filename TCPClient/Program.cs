using System;
using System.Net.Sockets;
using System.Text;

namespace TCPClient
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpClient client =
                new TcpClient("127.0.0.1", 5000);

            NetworkStream stream = client.GetStream();

            Console.WriteLine("Enter Message:");
            Console.WriteLine("Example: SetA-Two");

            string message = Console.ReadLine();

            byte[] data =
                Encoding.UTF8.GetBytes(message);

            stream.Write(data, 0, data.Length);

            Console.WriteLine("Message Sent");

            byte[] buffer = new byte[1024];

            int bytesRead;

            while ((bytesRead =
                stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                string response =
                    Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine("Server Response: " + response);
            }

            client.Close();

            Console.ReadLine();
        }
    }
}