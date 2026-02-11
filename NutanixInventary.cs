namespace proyectoNutanix;

using System.Text.Json.Serialization;
using System.Net.Http;

// Contenedor genérico para las respuestas de Nutanix
public class NutanixResponse<T>
{
    [JsonPropertyName("entities")]
    public List<T>? Entities { get; set; }
}


// defino la clase 
public class NutanixInventary
{
    public List<ClusterEntity> Clusters { get; set; } = new();
    public List<VmEntity> VirtualMachines { get; set; } = new();
    public List<HostEntity> Hosts { get; set; } = new();
}


// Clase para la información de los CLUSTERS
public class ClusterEntity
{
    // mapea el nombre del JSON en el que yo le indico en el String
    [JsonPropertyName("name")]
    //añado la ? para que no me de warning de cadena vacía
    public string? Name { get; set; }

    [JsonPropertyName("version")]
    public string? Version { get; set; }

    [JsonPropertyName("num_nodes")]
    public int NumNodes { get; set; }

    [JsonPropertyName("cluster_external_ipaddress")]
    public string? ExternalIp { get; set; }

    [JsonPropertyName("cluster_uuid")]
    public string? Uuid { get; set; }
}

// Clase para la información de las VMs
public class VmEntity
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("memory_mb")]
    public int MemoryMb { get; set; }

    [JsonPropertyName("num_vcpus")]
    public int Vcpus { get; set; }

    [JsonPropertyName("power_state")]
    public string? PowerState { get; set; }

    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }
}

// Clase para la información de los HOSTS (Nodos físicos)
public class HostEntity
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("service_vmexternal_ip")]
    public string? IpCvm { get; set; }

    [JsonPropertyName("hypervisor_address")]
    public string? IpHypervisor { get; set; }

    [JsonPropertyName("hypervisor_full_name")]
    public string? HypervisorVersion { get; set; }

    [JsonPropertyName("cpu_model")]
    public string? CpuModel { get; set; }
}



