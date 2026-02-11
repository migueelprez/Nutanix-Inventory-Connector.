//importacion de librerias
using System.Text;
using System.Net.Http.Headers;
namespace proyectoNutanix;

//creo la clase 
public class NutanixConector
{
    //defino el campo cliente
    public HttpClient Client { get; private set; }
    //constructor para incializar el cliente y el handler
    public NutanixConector()
    {
        var handler = new HttpClientHandler()
        {
            //le digo al programa que si encuentra un error de certificado no se detenga
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
        Client = new HttpClient(handler);
    }
    //metodo para pasar a seguro las credenciales
    //recibe usuario y password
    public void ValidCredentials(string user, string password)
    {
        var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{user}:{password}"));
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);
    }
    //metodo para decidir si se hace o no la conexion con la API
    public bool CorrectConection(NutanixInventary inventario,bool conectionFailed)
    {
        //condicional que comprueba si la conexion ha sido correcta o no 
        if(!conectionFailed)
        {
            Console.WriteLine("Conexion realizada de manera correcta.");
            //llamo al metodo que genera el xml y le paso el inventario
            XmlGenerator.createXml(inventario);
            return true;
        }
        else
        {
            Console.WriteLine("Ha ocurrido un error durante el requerimiento.");
            return false;
        }
    }

};


