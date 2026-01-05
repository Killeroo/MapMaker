using OSMParser;
using System.Diagnostics;
using System.Xml;
using System.Xml.Linq;

using ImageMagick;
using System;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

//https://wiki.openstreetmap.org/wiki/Tags
//https://wiki.openstreetmap.org/wiki/Map_features
//https://wiki.openstreetmap.org/wiki/Relief_maps
//https://wiki.openstreetmap.org/wiki/OSM_XML
namespace OSM_test
{
    internal class Program
    {
        
        private static float mapValue(float value, float fromLow, float fromHigh, float toLow, float toHigh)
        {
            
            return (MathF.Abs(value) - MathF.Abs(fromLow)) * (toHigh - toLow) / (MathF.Abs(fromHigh) - MathF.Abs(fromLow)) + toLow;
        }

        static void Main(string[] args)
        {
            const int width = 2048;
            const int height = 2048;


            string? osmPath = "map.osm";// Console.ReadLine();

            var image = new MagickImage(new MagickColor("#000000"), width, height);

            var drawable = new Drawables();
            drawable
                .StrokeColor(MagickColors.Red)
                //.FillColor(MagickColors.Orange)
                //.Line(1, 1, 100, 100)
                //.Point(3, 100)
                //.Bezier(new PointD[] { new PointD(20, 20), new(50, 50), new(35, 32), new(255, 100), new(400, 500) })
                .Ellipse(500, 500, 100, 100, 30, 30);

            //drawable.Draw(image);



            OsmMap map = new OsmMap();
            map.Parse(osmPath);

            double minBoundsX = map.BoundsMax.Longitude - map.BoundsMin.Longitude;

            foreach (var node in map.Nodes)
            {
                float x = mapValue((float)node.Value.Longitude, (float)map.BoundsMin.Longitude, (float)map.BoundsMax.Longitude, 0.0f, width);
                float y = mapValue((float)node.Value.Latitude, (float)map.BoundsMin.Latitude, (float)map.BoundsMax.Latitude, 0.0f, height);

                Console.WriteLine("{0} - {1} ", x, y);
                drawable.Ellipse(x, y, 20, 20, 0, 0);
                drawable.Point(x, y);
            }



            //List<Tag> wayTags = new();
            foreach (var way in map.Ways)
            {
                List<PointD> wayPoints = new();
                foreach (Node node in way.Value.Nodes)
                {
                    wayPoints.Add(
                        new(
                            mapValue((float)node.Longitude, (float)map.BoundsMin.Longitude, (float)map.BoundsMax.Longitude, 0.0f, width),
                            mapValue((float)node.Latitude, (float)map.BoundsMin.Latitude, (float)map.BoundsMax.Latitude, 0.0f, height)
                    ));
                    drawable.
                }

                drawable.StrokeColor(MagickColors.Azure);
                if (wayPoints.Count > 2)
                {
                    drawable.Bezier(wayPoints.ToArray());
                    //drawable.Polyline(wayPoints.ToArray());
                }
                else if (wayPoints.Count > 1)
                {
                    
                    drawable.Line(wayPoints[0].X, wayPoints[0].Y, wayPoints[1].X, wayPoints[1].Y);
                }
                else
                {
                    Console.WriteLine("It is possible....");
                }
            }

            //Dictionary<string, int> tagCount = new();
            //foreach (var tag in wayTags)
            //{
            //    if (!tagCount.ContainsKey(tag.Key))
            //    {
            //        tagCount.Add(tag.Key, 0);
            //    }

            //    tagCount[tag.Key]++;

            //    Console.WriteLine("{0}={1}", tag.Key, tag.Value);
            //}

            //foreach (var tag in tagCount)
            //{
            //    Console.WriteLine("{0} - {1}", tag.Key, tag.Value);
            //}

            drawable.Draw(image);



            image.Write("test.png");

            Console.WriteLine("Done");
            Console.ReadLine();

        }
    }
}