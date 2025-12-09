using CountriesData.Json;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class Map
    {
        public Header header;
        public float[] data;
    }

    [Serializable]
    public class Header
    {
        public int nx;
        public int ny;

        public int parameterCategory;
        public int parameterNumber;

        public float surface1Value;
    }

}