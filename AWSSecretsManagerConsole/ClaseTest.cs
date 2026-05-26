using AWSSecretsManagerConsole.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AWSSecretsManagerConsole
{
    public class ClaseTest
    {
        private KeysModel keys;

        public ClaseTest(KeysModel keys)
        {
            this.keys = keys;
        }

        public string GetApiKey()
        {
            return this.keys.Api;
        }
    }
}
