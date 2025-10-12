using Application.Interfaces;
using Castle.Core.Configuration;
using Microsoft.Extensions.Primitives;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musify.Tests.Controllers
{
    public class ConfigurationMock : Microsoft.Extensions.Configuration.IConfiguration
    {
        public string? this[string key] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public IEnumerable<Microsoft.Extensions.Configuration.IConfigurationSection> GetChildren()
        {
            throw new NotImplementedException();
        }

        public Mock<IConfiguration> GetConfigurationMock()
        {
            var mock = new Mock<IConfiguration>();
            return mock;
        }

        public IChangeToken GetReloadToken()
        {
            throw new NotImplementedException();
        }

        public Microsoft.Extensions.Configuration.IConfigurationSection GetSection(string key)
        {
            throw new NotImplementedException();
        }
    }
}
