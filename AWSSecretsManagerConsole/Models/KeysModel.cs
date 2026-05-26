using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace AWSSecretsManagerConsole.Models
{
    public class KeysModel
    {
        public string MySql { get; set; }
        public string Bucket { get; set; }
        public string Api { get; set; }
    }
}
