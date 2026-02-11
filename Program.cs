//importacion de librerias
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using proyectoNutanix;

//llamo a la configuración 
var config = FileConfig.Load("config.xml");

// llamo a la clase conector
var conector = new NutanixConector();
conector.ValidCredentials(config.User, config.Pass);

//creo la variable inventario para poder recoger todos mis objetos
var inventario = new NutanixInventary();

//url base a la cual vamos a realizar las peticiones
var baseUrl = $"https://{config.Ip}:{config.Port}/PrismGateway/services/rest/v2.0";

// array de endpoints concretos donde vamos a realizar cada peticion
string[] endpoints = { "/clusters", "/vms", "/hosts" };

//llamo al metodo que me comprueba la conexion con la API
bool CorrectConection = true;

//bucle que me recorre el array de endpoint para realizar cada peticion en conrecto
foreach (var endpoint in endpoints)
{
    // obtengo la respuesta a la peticion (url completa)
    var response = await conector.Client.GetAsync(baseUrl + endpoint);
    if (response.IsSuccessStatusCode)
    {
        // leemos el contenido como una cadena y lo volcamos en un json
        var json = await response.Content.ReadAsStringAsync();

        //condicional que vuelca en cada inventario lo que corresponde
        if (endpoint == "/clusters")
            //deserealizacion para que vuelque los datos obtenidos del json en un objeto
            inventario.Clusters = System.Text.Json.JsonSerializer.Deserialize<NutanixResponse<ClusterEntity>>(json)?.Entities ?? new();

        else if (endpoint == "/vms")
            inventario.VirtualMachines = System.Text.Json.JsonSerializer.Deserialize<NutanixResponse<VmEntity>>(json)?.Entities ?? new();

        else if (endpoint == "/hosts")
            inventario.Hosts = System.Text.Json.JsonSerializer.Deserialize<NutanixResponse<HostEntity>>(json)?.Entities ?? new();

        Console.WriteLine($"[OK] Datos de {endpoint} procesados.");
    }
    else
    {
         CorrectConection = false;
    }
}

    //llamo al metodo
    conector.CorrectConection(inventario, !CorrectConection);

    Console.WriteLine("Archivo XML generado con éxito: inventarioNutanix.xml");