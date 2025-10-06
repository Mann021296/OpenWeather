using System.Xml.Serialization;

namespace OpenWeather.Models
{
    [XmlRoot("current")]
    public class WeatherDataXml
    {
        [XmlElement("city")]
        public CityXml City { get; set; }

        [XmlElement("temperature")]
        public TemperatureXml Temperature { get; set; }

        [XmlElement("humidity")]
        public HumidityXml Humidity { get; set; }

        [XmlElement("weather")]
        public WeatherXml Weather { get; set; }

        [XmlElement("pressure")]
        public PressureXml Pressure { get; set; }

        [XmlElement("wind")]
        public WindXml Wind { get; set; }

        [XmlElement("clouds")]
        public CloudsXml Clouds { get; set; }

        [XmlElement("visibility")]
        public VisibilityXml Visibility { get; set; }
    }

    public class CityXml
    {
        [XmlAttribute("name")]
        public string Name { get; set; }

        [XmlAttribute("id")]
        public int Id { get; set; }

        [XmlElement("country")]
        public string Country { get; set; }

        [XmlElement("coord")]
        public CoordXml Coord { get; set; }
    }

    public class CoordXml
    {
        [XmlAttribute("lon")]
        public double Lon { get; set; }

        [XmlAttribute("lat")]
        public double Lat { get; set; }
    }

    public class TemperatureXml
    {
        [XmlAttribute("value")]
        public double Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }

        [XmlAttribute("min")]
        public double Min { get; set; }

        [XmlAttribute("max")]
        public double Max { get; set; }
    }

    public class HumidityXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }
    }

    public class WeatherXml
    {
        [XmlAttribute("value")]
        public string Value { get; set; }

        [XmlAttribute("number")]
        public int Number { get; set; }

        [XmlAttribute("icon")]
        public string Icon { get; set; }
    }

    public class PressureXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }
    }

    public class WindXml
    {
        [XmlElement("speed")]
        public WindSpeedXml Speed { get; set; }

        [XmlElement("direction")]
        public WindDirectionXml Direction { get; set; }
    }

    public class WindSpeedXml
    {
        [XmlAttribute("value")]
        public double Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class WindDirectionXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class CloudsXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class VisibilityXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }
    }
}
