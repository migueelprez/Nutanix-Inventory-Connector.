using System.Xml;

namespace proyectoNutanix;

//metodo para leer la configuración que le paso en el xml
public class FileConfig
{
    public string Ip { get; set; } = "";
    public string User { get; set; } = "";
    public string Pass { get; set; } = "";
    public string Port { get; set; } = "9440";

    public static FileConfig Load(string path)
    {
        //creo instancia para manipular el xml
        XmlDocument doc = new XmlDocument();
        //abro el archivo que se proporciona en la ruta del path
        doc.Load(path);

        // Buscamos el nodo <server />
        XmlNode? serverNode = doc.SelectSingleNode("//server");
        
        if (serverNode == null) throw new Exception("No se encontró la configuración del servidor en el XML.");

        //devuelvo los atributos 
        return new FileConfig
        {
            Ip = serverNode.Attributes?["address"]?.Value ?? "",
            User = serverNode.Attributes?["username"]?.Value ?? "",
            Pass = serverNode.Attributes?["password"]?.Value ?? "",
            Port = serverNode.Attributes?["port"]?.Value ?? "9440"
        };
    }
}