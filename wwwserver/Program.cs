using System.Net.Sockets;

const int Port = 12345;

Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
socket.Bind(new System.Net.IPEndPoint(System.Net.IPAddress.Any, Port));
socket.Listen(5);
System.Console.WriteLine($"Server listening on port {Port}");
while (true) {
    Socket client = socket.Accept();
    System.Console.WriteLine("Client connected");

    NetworkStream ns = new NetworkStream(client);
    StreamReader rd = new StreamReader(ns);
//    StreamWriter wr = new StreamWriter(ns);

    string? line = rd.ReadLine();
    Console.WriteLine($"Request: {line}");
    string[] parts = line?.Split(' ') ?? Array.Empty<string>();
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
        continue;
    }

    byte[] html = System.IO.File.ReadAllBytes(filepath);
    string htmlString = System.Text.Encoding.UTF8.GetString(html);
    htmlString = htmlString.Replace("$$", DateTime.Now.ToString());
    html = System.Text.Encoding.UTF8.GetBytes(htmlString);
    byte[] header = System.Text.Encoding.ASCII.GetBytes("HTTP/1.0 200 OK\r\nContent-Type: " + contentType + "\r\nContent-Length: " + html.Length + "\r\n\r\n");

    client.Send(header);
    client.Send(html);

    client.Shutdown(SocketShutdown.Both);
    client.Close();
}

// socket.Close();