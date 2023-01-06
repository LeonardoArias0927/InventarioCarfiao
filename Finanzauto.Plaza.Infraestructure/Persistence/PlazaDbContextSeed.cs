using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Infrastructure.Persistence
{
    public class PlazaDbContextSeed
    {
        public static async Task SeedAsync(PlazaDbContext context, ILoggerFactory loggerFactory)
        {
            if (!context.StatusVehicles!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.StatusVehicles!.AddRange(GetDefaultStatusVehicles());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Status Vehicle");
            }

            if (!context.TypeTransmissions!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeTransmissions!.AddRange(GetDefaultTypeTransmissions());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Type Transmission");
            }

            if (!context.Conditions!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Conditions!.AddRange(GetDefaultConditions());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Conditions");
            }

            if (!context.TypeFuels!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeFuels!.AddRange(GetDefaultTypeFuels());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Type Fuel");
            }

            if (!context.Cities!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Cities!.AddRange(GetDefaultCities());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Cities");
            }

            if (!context.Offices!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Offices!.AddRange(GetDefaultOffices());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Offices");
            }

            if (!context.TypeBodyworks!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeBodyworks!.AddRange(GetDefaultTypeBodyworks());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - TypeBodyworks");
            }

            if (!context.Services!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Services!.AddRange(GetDefaultServices());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Services");
            }

            if (!context.Origins!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Origins!.AddRange(GetDefaultOrigins());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Origins");
            }

            if (!context.Configurations!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Configurations!.AddRange(GetDefaultConfigurations());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Configurations");
            }

            if (!context.Terms!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Terms!.AddRange(GetDefaultTerms());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Terms");
            }

            if (!context.Features!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Features!.AddRange(GetDefaultFeatures());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Features");
            }

            if (!context.TypeTractions!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeTractions!.AddRange(GetDefaultTypeTraction());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Traction");
            }

            if (!context.Colserautos!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Colserautos!.AddRange(GetDefaultColserautos());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - colserautos");
            }

            if (!context.TypeRequests!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeRequests!.AddRange(GetDefaultTypeRequests());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - Type Requests");
            }

            if (!context.TypeVisits!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeVisits!.AddRange(GetDefaultTypeVisits());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - TypeVisits");
            }
        }
        public static IEnumerable<StatusVehicle> GetDefaultStatusVehicles()
        {
            return new List<StatusVehicle>
            {
                new StatusVehicle
                {
                    Name = "Por publicar",
                },
                new StatusVehicle
                {
                    Name = "Disponible",
                },
                new StatusVehicle
                {
                    Name = "En Tramite",
                },
                new StatusVehicle
                {
                    Name = "Comprado",
                },
                new StatusVehicle
                {
                    Name = "En Limpieza",
                },
                new StatusVehicle
                {
                    Name = "En Instalacion GPS",
                },
                new StatusVehicle
                {
                    Name = "En Alistamiento",
                },
                new StatusVehicle
                {
                    Name = "En Reparacion",
                },
                new StatusVehicle
                {
                    Name = "Reservado",
                },
                new StatusVehicle
                {
                    Name = "En Vitrina",
                },
                new StatusVehicle
                {
                    Name = "Pendiente",
                },
                new StatusVehicle
                {
                    Name = "Agendado",
                },
                new StatusVehicle
                {
                    Name = "Completado",
                },
                new StatusVehicle
                {
                    Name = "Pendiente cotización",
                },
                new StatusVehicle
                {
                    Name = "Agenda cotización",
                },
                new StatusVehicle
                {
                    Name = "Cotizado",
                }
            };
        }
        public static IEnumerable<TypeTransmission> GetDefaultTypeTransmissions()
        {
            return new List<TypeTransmission>
            {
                new TypeTransmission
                {
                    Name = "Automática",
                },
                new TypeTransmission
                {
                    Name = "Manual",
                }
            };
        }
        public static IEnumerable<Condition> GetDefaultConditions()
        {
            return new List<Condition>
            {
                new Condition
                {
                    Name = "Nuevo",
                    Code = "N"
                },
                new Condition
                {
                    Name = "Usado",
                    Code = "U"
                }
            };
        }
        public static IEnumerable<TypeFuel> GetDefaultTypeFuels()
        {
            return new List<TypeFuel>
            {
                new TypeFuel
                {
                    Name = "Diesel",
                },
                new TypeFuel
                {
                    Name = "Electrico",
                },
                new TypeFuel
                {
                    Name = "Gasolina",
                },
                new TypeFuel
                {
                    Name = "Híbrido",
                }
            };
        }
        public static IEnumerable<City> GetDefaultCities()
        {
            return new List<City>
            {
                new City
                {
                    Name = "Bogotá",
                }
            };
        }
        public static IEnumerable<Office> GetDefaultOffices()
        {
            return new List<Office>
            {
                new Office
                {
                    Name = "Av Americas # 50 - 50",
                    CityId = 1
                }
            };
        }
        public static IEnumerable<TypeBodywork> GetDefaultTypeBodyworks()
        {
            return new List<TypeBodywork>
            {
                new TypeBodywork
                {
                    Name = "SEDÁN"
                },
                new TypeBodywork
                {
                    Name = "HATCHBACK"
                },
                new TypeBodywork
                {
                    Name = "SUV"
                },
                new TypeBodywork
                {
                    Name = "CROSSOVER"
                },
                new TypeBodywork
                {
                    Name = "COUPÉ"
                },
                new TypeBodywork
                {
                    Name = "PICK-UP"
                },
                new TypeBodywork
                {
                    Name = "ROADSTER"
                },
                new TypeBodywork
                {
                    Name = "MINIVAN"
                }
            };
        }
        public static IEnumerable<Service> GetDefaultServices()
        {
            return new List<Service>
            {
                new Service
                {
                    Name = "Público"
                },
                new Service
                {
                    Name = "Particular"
                }
            };
        }
        public static IEnumerable<Origin> GetDefaultOrigins()
        {
            return new List<Origin>
            {
                new Origin
                {
                    Name = "Finanzauto"
                },
                new Origin
                {
                    Name = "Equirent"
                }
            };
        }
        public static IEnumerable<Configuration> GetDefaultConfigurations()
        {
            return new List<Configuration>
            {
                new Configuration
                {
                    Key = "routeImageVehicle",
                    Description = "Ruta para acceder a las imagenes de los vehiculos desde el servidor.",
                    Value = "https://www.finanzauto.info/LaPlaza/ImagesVehicle"
                },
                new Configuration
                {
                    Key = "emailPasswordRecovery",
                    Description = "Configuración envio de correo para restablecer contraseña.",
                    Value = "{\"Subject\":\"Restablecer contraseña\",\"From\": \"comunicaciones@finanzauto.com.co\", \"Port\": \"587\",\"Host\": \"smtp.gmail.com\",\"Password\": \"n0t1f01*\",\"Body\": \"<p>Para restablecer la contraseña por favor de click <a href={url}>aqui</a></p>\",\"Url\":\"https://www.finanzauto.info/LaPlaza/account/recovery-password?Token={token}\",\"To\":[\"{to}\"],\"Minutes\":60,\"CC\":\"\",\"BCC\":\"\"}"
                },
                new Configuration
                {
                    Key = "apiKey",
                    Description = "Configuración envio de correo para restablecer contraseña.",
                    Value = "018BF7AD-83FD-435E-B280-F08FF5416BD5"
                },
                new Configuration
                {
                    Key = "TiposIdentificacion",
                    Description = "Servicio para consultar tipos de identificación.",
                    Value = "http://www.finanzauto.info/Services/ApiPostgreSql/api/ConsultarTipoIdentificacion"
                },
                new Configuration
                {
                    Key = "MarcasVehiulo",
                    Description = "Servicio para consultar marcas de vehiculo.",
                    Value = "http://www.finanzauto.info/Services/ApiPostgreSql/api/ConsultasMarcaVehiculo"
                },
                new Configuration
                {
                    Key = "ClasesVehiculoPorMarca",
                    Description = "Servicio para consultar las clases de vehiculo segun la marca.",
                    Value = "http://www.finanzauto.info/Services/ApiPostgreSql/api/ConsultaClaseVehiculo"
                },
                new Configuration
                {
                    Key = "LineasVehiculoPorClase",
                    Description = "Servicio para consultar las lineas de vehiuclo segun la clase del vehiculo.",
                    Value = "http://www.finanzauto.info/Services/ApiPostgreSql/api/ConsultaModeloVehiculo"
                },
                new Configuration
                {
                    Key = "ModelosVehiuclo",
                    Description = "Servicio para consultar los modelos de vehiculo",
                    Value = "http://www.finanzauto.info/Services/ApiPostgreSql/api/ConsultaModeloVehiculo"
                },
                new Configuration
                {
                    Key = "ClaveServiciosQD",
                    Description = "",
                    Value = "ZmluYW56YXV0bzIwMjAq"
                },
                new Configuration
                {
                    Key = "SizeImageVehicle",
                    Description = "Limitar el tamaño de la imagen (escribir solo en números)",
                    Value = "20000"
                },
                new Configuration
                {
                    Key = "ExtensionsImageVehicle",
                    Description = "extenciones de imagenes permitidas para las imagenes del vehiculo (guardar sin espacios y separados por comas)",
                    Value = "png,jpg"
                },
                new Configuration
                {
                    Key = "PorcentajeCuotaInicial",
                    Description = "porcentaje para el calculo de lacuota inicial, colocar el valor real y no como porcentaje, por ejemplo 50% -> 0,50",
                    Value = "0,01"
                },
                new Configuration
                {
                    Key = "PorcentajeInteresVehiculo",
                    Description = "porcentaje de intereses por defecto con el que se hacen los calculos al registrar o actualizar el vehiculo (decimales deben ir separados por [,] )",
                    Value = "2,25"
                },
                new Configuration
                {
                    Key = "TasaGaviota",
                    Description = "Dato de tipo booleano que define somar la tasa de interes que trae los servicios maestros conectados a gaviota, o si toma la tasa de intue esta por defecto ta tabla de configuracion [PorcentajeInteresVehiculo] (acepta: true/false o 1/0)",
                    Value = "True"
                },
                new Configuration
                {
                    Key = "ServicioTasaGaviota",
                    Description = "Estructura: url del servicio mastro para obtener la tasa de interes de gaviota, key, clave, (cada uno de los elementos deben ir separados por coma [,] y solo son permitidas 3 llaves en el orden en el que se indicaron al inicio de la descripción, el apykey se envia en el header)",
                    Value = "http://localhost:8081/api/v1/Fee,XApiKey,pgH7QzFHfI~5Uzsd3wRvtTwlasdS"
                },
                new Configuration
                {
                    Key = "LetraTasaGaviota",
                    Description = "es el id de la tasa que se debe tomar del listado de la respuesta del ServicioTasaGaviota",
                    Value = "B"
                },
                new Configuration
                {
                    Key = "EstadosProcesosFirma",
                    Description = "Estados Firmado/no firmado de el procso de firma en la base de datos Request. Deben ir separados por comas (IdEstadoSinFirmar,IdEstadoFirmado)",
                    Value = "6,8"
                },
                new Configuration
                {
                    Key = "CredencialesTokenAutentic",
                    Description = "Para el logueo del token colocar datos separados por coma, en el siguiente orden: url,client_id,client_secret,audience,grant_type",
                    Value = "https://stag-mpl-fabricacredito.us.auth0.com/oauth/token,q82gjyiNXzaxJzEj7F5BAhAjwb7xgdlP,gwTH8NOI7EPSNdBFL8OcZz8154V1AFDtQxj1yK4N72-E_UtBn5sEoACTGSWHSpqw,qa-mpl.autenticsign.com,client_credentials"
                }


            };
        }
        public static IEnumerable<Term> GetDefaultTerms()
        {
            return new List<Term>
            {
                new Term
                {
                    NumMonths = 6,
                    Default = false
                },
                new Term
                {
                    NumMonths = 12,
                    Default = false
                },
                new Term
                {
                    NumMonths = 18,
                    Default = false
                },
                new Term
                {
                    NumMonths = 24,
                    Default = false
                },
                new Term
                {
                    NumMonths = 30,
                    Default = false
                },
                new Term
                {
                    NumMonths = 36,
                    Default = false
                },
                new Term
                {
                    NumMonths = 42,
                    Default = false
                },
                new Term
                {
                    NumMonths = 54,
                    Default = false
                },
                new Term
                {
                    NumMonths = 60,
                    Default = true
                },
                new Term
                {
                    NumMonths = 66,
                    Default = false
                },
                new Term
                {
                    NumMonths = 72,
                    Default = false
                }
            };
        }
        public static IEnumerable<Feature> GetDefaultFeatures()
        {
            return new List<Feature>
            {
                new Feature
                {
                    Name = "Seguro de vida",
                    Value = 1300,
                    IsPorcentage = false,
                    CalculationPeriod = 1000000,
                    Active = true,
                },
                new Feature
                {
                    Name = "Seguro de VH",
                    Value = 0.02M,
                    IsPorcentage = true,
                    CalculationPeriod = 0,
                    Active = false,
                },
                new Feature
                {
                    Name = "Seguro Protección financiera",
                    Value = 0.06M,
                    IsPorcentage = true,
                    CalculationPeriod = 0,
                    Active = true,
                },
                new Feature
                {
                    Name = "Seguro Accidentes",
                    Value = 12900,
                    IsPorcentage = false,
                    CalculationPeriod = 0,
                    Active = true,
                },
                new Feature
                {
                    Name = "Lavadas Ilimitadas",
                    Value = 50000,
                    IsPorcentage = false,
                    CalculationPeriod = 0,
                    Active = true,
                },
                new Feature
                {
                    Name = "GPS",
                    Value = 60000,
                    IsPorcentage = false,
                    CalculationPeriod = 0,
                    Active = true,
                },
                new Feature
                {
                    Name = "Bonaparte",
                    Value = 0,
                    IsPorcentage = false,
                    CalculationPeriod = 0,
                    Active = true,
                }

            };
        }
        public static IEnumerable<TypeTraction> GetDefaultTypeTraction()
        {
            return new List<TypeTraction>
            {
                new TypeTraction
                {
                    Name = "4x2",
                },
                new TypeTraction
                {
                    Name = "4x4",
                }
            };
        }
        public static IEnumerable<Colserauto> GetDefaultColserautos()
        {
            return new List<Colserauto>
            {
                new Colserauto
                {
                    Name = "Dirección",
                    Type = "string"
                },
                new Colserauto
                {
                    Name = "Aire acondicionado",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Sonido",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Radio",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Epejos eléctricos",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Alarma",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Sensor de parqueo",
                    Type = "bool"
                },
                new Colserauto
                {
                    Name = "Latoneria",
                    Type = "Numerico"
                },
                new Colserauto
                {
                    Name = "Pintura",
                    Type = "Numerico"
                },
                new Colserauto
                {
                    Name = "Vidrios",
                    Type = "Numerico"
                },
                new Colserauto
                {
                    Name = "Chasis",
                    Type = "Numerico"
                },
                new Colserauto
                {
                    Name = "Tapiceria",
                    Type = "Numerico"
                },
                new Colserauto
                {
                    Name = "Fugas de fluidos",
                    Type = "Numerico"
                }
            };
        }
        public static IEnumerable<TypeRequest> GetDefaultTypeRequests()
        {
            return new List<TypeRequest>
            {
                new TypeRequest
                {
                    Name = "Reparación",
                    Active = true
                },
                new TypeRequest
                {
                    Name = "Limpieza",
                    Active = true
                },
                new TypeRequest
                {
                    Name = "Alistamiento",
                    Active = true
                },
                new TypeRequest
                {
                    Name = "Instalación GPS",
                    Active = true
                }
            };
        }
        public static IEnumerable<TypeVisit> GetDefaultTypeVisits()
        {
            return new List<TypeVisit>
            {
                new TypeVisit
                {
                    Name = "Visita en taller",
                    Active = true
                },
                new TypeVisit
                {
                    Name = "Visita a domicilio",
                    Active = true
                }
            };
        }
    }
}
