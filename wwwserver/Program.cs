using System.Net.Sockets;

const int Port = 12345;

Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
socket.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Any, Port));
socket.Listen(5);
System.Console.WriteLine($"Server listening on port {Port}");
while (true) {
    Socket client = socket.Accept();
    System.Console.WriteLine("Client connected");

    new System.Threading.Thread(() => {
    client.ReceiveTimeout = 500;
    byte[] rq = new byte[1024];
    try {
        int received = client.Receive(rq);
        string line = System.Text.Encoding.ASCII.GetString(rq, 0, received).Split("\r\n")[0];

    Console.WriteLine($"Request: {line}, total received: {received}");
    string[] parts = line?.Split(' ') ?? Array.Empty<string>();

    if (parts.Length < 2) {
        System.Console.WriteLine("Bad Request: " + line);
        client.Send(System.Text.Encoding.ASCII.GetBytes("HTTP/1.0 400 Bad Request\r\nContent-Type: text/html\r\n\r\nBad Request"));
        client.Shutdown(SocketShutdown.Both);
        client.Close();
        return;
    }

    string filename = parts[1];
    if (filename == "/") filename = "/index.html";
    string extension = System.IO.Path.GetExtension(filename);
    string contentType = extension switch {
        ".html" => "text/html",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
    string filepath = "wwwroot" + filename;
    //string html = System.IO.File.ReadAllText("wwwroot/index.html");
    if (!System.IO.File.Exists(filepath)) {
        client.Send(System.Text.Encoding.ASCII.GetBytes("HTTP/1.0 404 Not Found\r\nContent-Type: text/html\r\n\r\nNicht gefunden!"));
        client.Shutdown(SocketShutdown.Both);
        client.Close();
        return;
    }

    byte[] html = System.IO.File.ReadAllBytes(filepath);
    // string htmlString = System.Text.Encoding.UTF8.GetString(html);
    // htmlString = htmlString.Replace("$$", DateTime.Now.ToString());
    // html = System.Text.Encoding.UTF8.GetBytes(htmlString);
    byte[] header = System.Text.Encoding.ASCII.GetBytes("HTTP/1.0 200 OK\r\nContent-Type: " + contentType + "\r\nContent-Length: " + html.Length + "\r\n\r\n");

    client.Send(header);
    client.Send(html);

    client.Shutdown(SocketShutdown.Both);
    client.Close();
    } catch (SocketException ex) {
        System.Console.WriteLine("Socket exception: " + ex.Message);
        client.Shutdown(SocketShutdown.Both);
        client.Close();
        return;
    }
    }).Start();
}

// socket.Close();