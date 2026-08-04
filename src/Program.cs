using System.Net;
using System.Net.Sockets;
using System.Text;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

TcpListener server = new TcpListener(IPAddress.Any, 6379);
    server.Start();
AcceptClient(server);
static void AcceptClient(TcpListener server)
{
    while (true)
    {
     Socket client = server.AcceptSocket();
     _ = Task.Run(() =>  ReadCommand(client));   
    }
}
static void ReadCommand(Socket client)
{
    byte[] buffer = new byte[1024];
    while (true)
    {
        int bytesRead = client.Receive(buffer);
        if (bytesRead == 0)
        {
            break;
        }
        client.Send(Encoding.UTF8.GetBytes("+PONG\r\n"));
    }
    client.Close();
}