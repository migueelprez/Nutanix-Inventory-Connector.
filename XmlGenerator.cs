using System;
using System.Xml;

namespace proyectoNutanix;

public class XmlGenerator()
{
    public static void createXml(NutanixInventary datos)
    {

        // generar un metodo para crear el documento XML que reciba toda la información de mis objetos
        XmlDocument xml = new XmlDocument();

        //creo el nodo raíz del documento (elemento principal/padre del XML)
        XmlNode root = xml.CreateElement("NutanixInventary");
        xml.AppendChild(root);


        //-------------------------CLUSTERS-------------------------------//
        //nodo raiz
        XmlNode clustersNode = xml.CreateElement("Clusters");
        root.AppendChild(clustersNode);

        //bucle para recorrer todos los elementos de los cluster
        foreach (var c in datos.Clusters)
        {
            //elemento padre
            XmlElement clusterContainer = xml.CreateElement("ClusterContainer");
            //atributos 
            clusterContainer.SetAttribute("name", c.Name);
            clusterContainer.SetAttribute("version", c.Version);
            clusterContainer.SetAttribute("hostsCount", c.NumNodes.ToString());
            clusterContainer.SetAttribute("externalIp", c.ExternalIp);
            clusterContainer.SetAttribute("UUID", c.Uuid ?? "N/A");

            //agrego el elemento completo al nodo principal
            clustersNode.AppendChild(clusterContainer);
        }


        //-----------------------------MACHINES------------------------------------//
        //nodo raiz
        XmlNode vmsNode = xml.CreateElement("Machines");
        root.AppendChild(vmsNode);

        //bucle para recorrer todos los elementos de la MV
        foreach (var v in datos.VirtualMachines)
        {
            //elemento padre
            XmlElement vmsContainer = xml.CreateElement("vmsContainer");
            //atributos
            vmsContainer.SetAttribute("name",v.Name);
            vmsContainer.SetAttribute("memory_mb",v.MemoryMb.ToString());
            vmsContainer.SetAttribute("num_vcpus",v.Vcpus.ToString());
            vmsContainer.SetAttribute("power_state",v.PowerState);
            vmsContainer.SetAttribute("uuid",v.Uuid);
            //agregamos el elemento el nodo principal
            vmsNode.AppendChild(vmsContainer);
        }


        //------------------------------------HOSTS-------------------------------------//
        //nodo raiz
        XmlNode hostsNode = xml.CreateElement("Hosts");
        root.AppendChild(hostsNode);
        //bucle para recorrer todos los elementos del host
        foreach (var h in datos.Hosts)
        {
            //creo el elemento 
            XmlElement hostContainer = xml.CreateElement("hostContainer");
            //atributos
            hostContainer.SetAttribute("name",h.Name);
            hostContainer.SetAttribute("service_vmexternal_ip",h.IpCvm);
            hostContainer.SetAttribute("hypervisor_adress",h.IpHypervisor);
            hostContainer.SetAttribute("hypervisor_full_name",h.HypervisorVersion);
            hostContainer.SetAttribute("cpu_model",h.CpuModel);
            //agrego el elemento al nodo raiz
            hostsNode.AppendChild(hostContainer);
        }

        //escribe el xml
        xml.Save("inventarioNutanix.xml");
    }
}