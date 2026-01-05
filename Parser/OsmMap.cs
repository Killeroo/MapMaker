using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace OSMParser
{
    public struct Coordinate
    {
        public double Latitude;
        public double Longitude;
    }

    // TODO: Use hasAttributes
    public class OsmMap
    {
        public float Version = 0.0f;
        public string Generator = string.Empty;
        public Coordinate BoundsMin;
        public Coordinate BoundsMax;

        public readonly Dictionary<long, Node> Nodes = new();
        public readonly Dictionary<long, Way> Ways = new();
        public readonly Dictionary<long, Relation> Relations = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <exception cref=""
        public void Parse(string path)
        {
            XmlDocument? doc = new();
            XmlElement? rootElement = null;

            // Attempt to load xml and root OSM element
            doc.Load(path);
            rootElement = doc["osm"];
            
            
            //doc.HasChildNodes

            Version = (float)Convert.ToDouble(rootElement.Attributes["version"].Value);
            Generator = rootElement.Attributes["generator"].Value;

            // The first node should be the map bounds
            if (rootElement.FirstChild != null && rootElement.FirstChild.Name == "bounds")
            {
                XmlNode BoundsNode = rootElement.FirstChild;
                BoundsMin.Latitude = Convert.ToDouble(BoundsNode.Attributes["minlat"].Value);
                BoundsMin.Longitude = Convert.ToDouble(BoundsNode.Attributes["minlon"].Value);
                BoundsMax.Latitude = Convert.ToDouble(BoundsNode.Attributes["maxlat"].Value);
                BoundsMax.Longitude = Convert.ToDouble(BoundsNode.Attributes["maxlon"].Value);
            }
            else
            {
                // We probably have a problem if this is not the first node?
            }

            // Load nodes first
            XmlNodeList nodesElementList = rootElement.GetElementsByTagName("node");
            foreach (XmlElement? nodeElement in nodesElementList)
            {
                Node node = new()
                {
                    Id = Convert.ToInt64(nodeElement.Attributes["id"].Value),
                    Visible = Convert.ToBoolean(nodeElement.Attributes["visible"].Value),
                    Latitude = Convert.ToDouble(nodeElement.Attributes["lat"].Value),
                    Longitude = Convert.ToDouble(nodeElement.Attributes["lon"].Value),
                    Timestamp = nodeElement.Attributes["timestamp"].Value,
                };
                
                XmlNodeList tagsList = nodeElement.GetElementsByTagName("tag");
                foreach (XmlElement? tagElement in tagsList)
                {
                    node.Tags.Add(new Tag()
                    {
                        Key = tagElement.Attributes["k"].Value,
                        Value = tagElement.Attributes["v"].Value,
                    });
                }

                Nodes.Add(node.Id, node);
            }

            // Next parse ways
            XmlNodeList wayElementList = rootElement.GetElementsByTagName("way");
            foreach (XmlElement? wayElement in wayElementList)
            {
                Way way = new()
                {
                    Id = Convert.ToInt64(wayElement.Attributes["id"].Value),
                    Visible = Convert.ToBoolean(wayElement.Attributes["visible"].Value),
                    Timestamp = wayElement.Attributes["timestamp"].Value,
                };

                // Create a list of nodes in way
                XmlNodeList nodeReferenceElemenets = wayElement.GetElementsByTagName("nd");
                foreach (XmlNode referenceElement in nodeReferenceElemenets)
                {
                    long nodeId = Convert.ToInt64(referenceElement.Attributes["ref"].Value);
                    if (Nodes.ContainsKey(nodeId))
                    {
                        way.Nodes.Add(Nodes[nodeId]);
                    }
                }

                XmlNodeList tagsList = wayElement.GetElementsByTagName("tag");
                foreach (XmlElement? tagElement in tagsList)
                {
                    way.Tags.Add(new Tag()
                    {
                        Key = tagElement.Attributes["k"].Value,
                        Value = tagElement.Attributes["v"].Value,
                    });
                }

                Ways.Add(way.Id, way);
            }

            // Parse the relations
            XmlNodeList relationElementList = rootElement.GetElementsByTagName("relation");
            foreach (XmlElement? relationElement in relationElementList)
            {
                Relation relation = new()
                {
                    Id = Convert.ToInt64(relationElement.Attributes["id"].Value),
                    Visible = Convert.ToBoolean(relationElement.Attributes["visible"].Value),
                    Timestamp = relationElement.Attributes["timestamp"].Value,
                };

                // Parse members of the relation
                XmlNodeList nodeReferenceElements = relationElement.GetElementsByTagName("mamber");
                foreach (XmlNode referenceElement in nodeReferenceElements)
                {
                    string memberType = referenceElement.Attributes["ref"].Value;
                    long memberId = Convert.ToInt64(referenceElement.Attributes["id"].Value);
                    string memberRole = referenceElement.Attributes["role"].Value;

                    switch (memberType)
                    {
                        case "way":
                            {
                                if (Ways.ContainsKey(memberId))
                                {
                                    relation.Ways.Add((Ways[memberId], memberRole));
                                }
                                break;
                            }
                        case "node":
                            {
                                if (Nodes.ContainsKey(memberId))
                                {
                                    relation.Nodes.Add((Nodes[memberId], memberRole));
                                }
                                break;
                            }
                    }
                }

                // Parse any tags
                XmlNodeList tagsList = relationElement.GetElementsByTagName("tag");
                foreach (XmlElement? tagElement in tagsList)
                {
                    relation.Tags.Add(new Tag()
                    {
                        Key = tagElement.Attributes["k"].Value,
                        Value = tagElement.Attributes["v"].Value,
                    });
                }

                Relations.Add(relation.Id, relation);
            }
        }
    }
}
