using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MyTcpListener;

public class MyTcpListener
{
    public static void Main()
    {
        const int port = 8000;
        IPAddress localAddr = IPAddress.Parse("127.0.0.1");
        TcpListener server = new TcpListener(localAddr, port);

        try
        {
            server.Start();
            Console.WriteLine($"Server HTTP running on http://localhost:{port}/");

            while (true)
            {
                using TcpClient client = server.AcceptTcpClient();
                using NetworkStream stream = client.GetStream();

                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                // Convert the request in a string.
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine("Received request: \n" + request);

                // Content with the body of the http response
                string htmlContent = "<html><body><hi>Hello! Http server working!. </h1></body></html>";

                // Headers
                string response = "HTTP/1.1 200 OK\r\n" +
                    "Content-type: text/html; charset=UTF-8\r\n" +
                    $"Content-Length: {Encoding.UTF8.GetByteCount(htmlContent)}\r\n" +
                    "Connection: close\r\n" +
                    "\r\n" +
                    htmlContent;

                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(responseBytes, 0, responseBytes.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        finally
        {
            server.Stop();
        }
    }
}


