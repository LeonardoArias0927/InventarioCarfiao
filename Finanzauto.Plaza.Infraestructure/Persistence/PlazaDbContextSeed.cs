using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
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

            if (!context.TypeEstimates!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeEstimates!.AddRange(GetDefaultTypeEstimates());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - TypeEstimates");
            }

            if (!context.TypeRequestAlerts!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.TypeRequestAlerts!.AddRange(GetDefaultTypeRequestAlert());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - TypeRequestAlert");
            }
            
            if (!context.Rates!.Any())
            {
                var logger = loggerFactory.CreateLogger<PlazaDbContext>();
                context.Rates!.AddRange(GetDefaultRates());
                await context.SaveChangesAsync();
                logger.LogInformation("Insertando datos predeterminados - TypeRequestAlert");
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
                    Value = "2000000"
                },
                new Configuration
                {
                    Key = "ExtensionsImageVehicle",
                    Description = "extenciones de imagenes permitidas para las imagenes del vehiculo (guardar sin espacios y separados por comas)",
                    Value = "png,jpg,jpeg"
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
                },
                new Configuration
                {
                    Key = "ResolucionImagenVehiculo",
                    Description = "Tamaño minimo que debe tener la imagen para que se vea bien (ancho,alto). ingesar sin espacios y separado por coma",
                    Value = "1080,720"
                },
                new Configuration
                {
                    Key = "IvaRequest",
                    Description = "Iva aplicado para los calculos de las solicitudes (reparaciones, alistamientos, GPS...)",
                    Value = "0.19"
                },
                new Configuration
                {
                    Key = "routeImageRequest",
                    Description = "Ruta para acceder a las imagenes de los detalles del request desde el servidor.",
                    Value = "https://www.finanzauto.info/LaPlaza/ImagesRequest"
                },
                new Configuration
                {
                    Key = "PorcentajeDelSalarioMinimo",
                    Description = "porcentaje que se toma del salario minimo y Valor del salario minimo para calculo de la prima en seguro vehiculo",
                    Value = "60,1160000"
                },
                new Configuration
                {
                    Key = "PorcentajeAdicionalSeguroVehiculo",
                    Description = "porcentage que se le adiciona al seguro del vehiculo de acuerdo a la marca y clase del veiculo (registrar separado por , sin espacios)",
                    Value = "30,20,10"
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
                    Type = "numeric"
                },
                new Colserauto
                {
                    Name = "Pintura",
                    Type = "numeric"
                },
                new Colserauto
                {
                    Name = "Vidrios",
                    Type = "numeric"
                },
                new Colserauto
                {
                    Name = "Chasis",
                    Type = "numeric"
                },
                new Colserauto
                {
                    Name = "Tapiceria",
                    Type = "numeric"
                },
                new Colserauto
                {
                    Name = "Fugas de fluidos",
                    Type = "numeric"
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
        public static IEnumerable<TypeEstimate> GetDefaultTypeEstimates()
        {
            return new List<TypeEstimate>
            {
                new TypeEstimate
                {
                    Name = "Aceite y Filtro Motor",
                },
                new TypeEstimate
                {
                    Name = "Pastillas y Discos de Freno del y tra",
                },
                new TypeEstimate
                {
                    Name = "Batería",
                },
                new TypeEstimate
                {
                    Name = "Fuga de Refrigerante",
                },
                new TypeEstimate
                {
                    Name = "Fugas de Aceite (fuga constante)",
                },
                new TypeEstimate
                {
                    Name = "Fugas de Aceite (sea humedad)",
                },
                new TypeEstimate
                {
                    Name = "Kit de Repartición",
                },
                new TypeEstimate
                {
                    Name = "Soportes de Motor",
                },
                new TypeEstimate
                {
                    Name = "Filtro A/A",
                },
                new TypeEstimate
                {
                    Name = "Filtro de Aire Motor",
                },
                new TypeEstimate
                {
                    Name = "Guardapolvos Eje",
                },
                new TypeEstimate
                {
                    Name = "Guardapolvos Caja Dirección",
                },
                new TypeEstimate
                {
                    Name = "Fugas Transmisión",
                },
                new TypeEstimate
                {
                    Name = "Fugas Caja de Dirección",
                },
                new TypeEstimate
                {
                    Name = "Bujes de Tijera",
                },
                new TypeEstimate
                {
                    Name = "Tijeras",
                },
                new TypeEstimate
                {
                    Name = "Axiales",
                },
                new TypeEstimate
                {
                    Name = "Amortiguadores",
                },
                new TypeEstimate
                {
                    Name = "Topes Amortiguadores",
                },
                new TypeEstimate
                {
                    Name = "Bandas de Freno",
                },
                new TypeEstimate
                {
                    Name = "Cambio de Refrigerante\r\n",
                },
                new TypeEstimate
                {
                    Name = "Bombillos y Luces ext e int.\r\n",
                },
                new TypeEstimate
                {
                    Name = "Liquido de Frenos\r\n",
                },
                new TypeEstimate
                {
                    Name = "Soportes de Caja\r\n",
                },
                new TypeEstimate
                {
                    Name = "Terminales de Dirección\r\n",
                },
                new TypeEstimate
                {
                    Name = "Rotulas\r\n",
                },
                new TypeEstimate
                {
                    Name = "Extintor Vencido\r\n",
                },
                new TypeEstimate
                {
                    Name = "Llantas\r\n",
                },
                new TypeEstimate
                {
                    Name = "Brazos de Dirección\r\n",
                },
                new TypeEstimate
                {
                    Name = "Fugas Diferencial/Transfer\r\n",
                },
                new TypeEstimate
                {
                    Name = "Rodamientos\r\n",
                },
                new TypeEstimate
                {
                    Name = "Copa Rines Golpeados\r\n",
                },
                new TypeEstimate
                {
                    Name = "Mano de Obra\r\n",
                },
                new TypeEstimate
                {
                    Name = "Kit de carretera\r\n",
                },
                new TypeEstimate
                {
                    Name = "SPV",
                },
                new TypeEstimate
                {
                    Name = "Plumillas Del, Tras",
                },
                new TypeEstimate
                {
                    Name = "Esparragos llanta DEL, DER",
                },
                new TypeEstimate
                {
                    Name = "Esparragos llanta DEL, DER",
                },
                new TypeEstimate
                {
                    Name = "Limpia Freno",
                },
                new TypeEstimate
                {
                    Name = "Protector bajo motor ",
                },
                new TypeEstimate
                {
                    Name = "Bujias",
                },
                new TypeEstimate
                {
                    Name = "Espejos",
                },
                new TypeEstimate
                {
                    Name = "Stop Izq. Completo",
                },
                new TypeEstimate
                {
                    Name = "Stop Der.",
                },
                new TypeEstimate
                {
                    Name = "Tercer Stop",
                },
                new TypeEstimate
                {
                    Name = "Cambio Compensor A/C",
                },
                new TypeEstimate
                {
                    Name = "Revisión Mecanismo Plumillas ",
                },
                new TypeEstimate
                {
                    Name = "Cambio Direccional Espejo",
                },
                new TypeEstimate
                {
                    Name = "Tapa Espejos",
                },
                new TypeEstimate
                {
                    Name = "Cambio Mecanismo de Llave",
                },
                new TypeEstimate
                {
                    Name = "Cambio Rejillas Ducto A/C",
                },
                new TypeEstimate
                {
                    Name = "Kit de Embrague ",
                },
                new TypeEstimate
                {
                    Name = "Bomba de Agua ",
                },
                new TypeEstimate
                {
                    Name = "Aceite Caja ",
                },
                new TypeEstimate
                {
                    Name = "Retenes Eje Caja",
                },
                new TypeEstimate
                {
                    Name = "Guaya Embrague ",
                },
                new TypeEstimate
                {
                    Name = "Seguro Rosca (Gato)",
                },
                new TypeEstimate
                {
                    Name = "Suspender Pernos de Seguridad ",
                },
                new TypeEstimate
                {
                    Name = "Pernos Nuevos",
                },
                new TypeEstimate
                {
                    Name = "Bomba Dirección",
                },
                new TypeEstimate
                {
                    Name = "Templetes Puertas Del.",
                },
                new TypeEstimate
                {
                    Name = "Filtro Polen ",
                },
                new TypeEstimate
                {
                    Name = "Frontal Radiador ",
                },
                new TypeEstimate
                {
                    Name = "Revisión Alternador ",
                },
                new TypeEstimate
                {
                    Name = "Cambio Radio ",
                },
                new TypeEstimate
                {
                    Name = "Liquido Refrigerante ",
                },
                new TypeEstimate
                {
                    Name = "Tarro Liquido Refrigerante ",
                },
                new TypeEstimate
                {
                    Name = "Gato",
                },
                new TypeEstimate
                {
                    Name = "Terminales de Axiales ",
                },
                new TypeEstimate
                {
                    Name = "Campanas ",
                },
                new TypeEstimate
                {
                    Name = "Cilindros Freno ",
                },
                new TypeEstimate
                {
                    Name = "Kit de Graduación Frenos ",
                },
                new TypeEstimate
                {
                    Name = "Cambio Palomera",
                },
                new TypeEstimate
                {
                    Name = "Tapa Exploradora ",
                },
                new TypeEstimate
                {
                    Name = "Farolas ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo salida A/C",
                },
                new TypeEstimate
                {
                    Name = "Silicona ",
                },
                new TypeEstimate
                {
                    Name = "Anillo Tapon ",
                },
                new TypeEstimate
                {
                    Name = "Revisión Vidrio Piloto ",
                },
                new TypeEstimate
                {
                    Name = "Kit de Accesorios ",
                },
                new TypeEstimate
                {
                    Name = "Instalación Altas",
                },
                new TypeEstimate
                {
                    Name = "Rin",
                },
                new TypeEstimate
                {
                    Name = "Tapa Bomber",
                },
                new TypeEstimate
                {
                    Name = "Horquilla",
                },
                new TypeEstimate
                {
                    Name = "Antena ",
                },
                new TypeEstimate
                {
                    Name = "Caucho Pedal Freno ",
                },
                new TypeEstimate
                {
                    Name = "Volante Hidraulico ",
                },
                new TypeEstimate
                {
                   Name = "Reten cigueñal y Reten Volante ",
                },
                new TypeEstimate
                {
                    Name = "Cajas de Dirección",
                },
                new TypeEstimate
                {
                    Name = "Tablero Motor ",
                },
                new TypeEstimate
                {
                    Name = "Presostato de Aceite ",
                },
                new TypeEstimate
                {
                    Name = "Ducto de Aire ",
                },
                new TypeEstimate
                {
                    Name = "Triseta del Eje ",
                },
                new TypeEstimate
                {
                    Name = "Boceles",
                },
                new TypeEstimate
                {
                    Name = "Kit Correa de Repartición ",
                },
                new TypeEstimate
                {
                    Name = "Empaque Tapa Valvulas",
                },
                new TypeEstimate
                {
                    Name = "Hieleta de Recuperación ",
                },
                new TypeEstimate
                {
                    Name = "Termostato con Base",
                },
                new TypeEstimate
                {
                    Name = "Guardapolvo Amortiguadores",
                },
                new TypeEstimate
                {
                    Name = "Copelas con Rodamientos",
                },
                new TypeEstimate
                {
                    Name = "Paquete de Bobinas",
                },
                new TypeEstimate
                {
                    Name = "Kit de Graduación Bandas",
                },
                new TypeEstimate
                {
                    Name = "Tapa de Deposito Limpiavidrios ",
                },
                new TypeEstimate
                {
                    Name = "Filtro Habitaculo ",
                },
                new TypeEstimate
                {
                    Name = "Mando Luces",
                },
                new TypeEstimate
                {
                    Name = "Tapa Luz Blanca",
                },
                new TypeEstimate
                {
                    Name = "Cinturon de Seguridad Conductor ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Puerta Copiloto",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Rieles Silla Copiloto ",
                },
                new TypeEstimate
                {
                    Name = "Botones Elevavidrios ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Seguro Puerta Conductor",
                },
                new TypeEstimate
                {
                    Name = "Ajuste Plasticos Habiltaculo ",
                },
                new TypeEstimate
                {
                    Name = "Embellecer Bomper ",
                },
                new TypeEstimate
                {
                    Name = "Paso Ruedas",
                },
                new TypeEstimate
                {
                    Name = "Correa Accesorios ",
                },
                new TypeEstimate
                {
                   Name = "Limpiador Cuerpo Acelerador ",
                },
                new TypeEstimate
                {
                    Name = "Filtro Combustible ",
                },
                new TypeEstimate
                {
                    Name = "Mangera Ducto Aire",
                },
                new TypeEstimate
                {
                    Name = "Coopelas ",
                },
                new TypeEstimate
                {
                    Name = "Revisión de portavasos",
                },
                new TypeEstimate
                {
                    Name = "Muñeco",
                },
                new TypeEstimate
                {
                    Name = "Guaya Polvo Caja ",
                },
                new TypeEstimate
                {
                    Name = "Revisión Rosiador Limpiabrizas ",
                },
                new TypeEstimate
                {
                    Name = "Revisión Tapa Combustible ",
                },
                new TypeEstimate
                {
                    Name = "Revisión Cauchos",
                },
                new TypeEstimate
                {
                    Name = "Cambio Parrillas Persina",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Ventanas",
                },
                new TypeEstimate
                {
                    Name = "Embellecedor de llantas",
                },
                new TypeEstimate
                {
                    Name = "Embellecedor de puertas",
                },
                new TypeEstimate
                {
                    Name = "Lavado Inyectores",
                },
                new TypeEstimate
                {
                    Name = "Tuercas",
                },
                new TypeEstimate
                {
                    Name = "Suspender Seguro Llanta ",
                },
                new TypeEstimate
                {
                    Name = "Cambio Traga Luz ",
                },
                new TypeEstimate
                {
                    Name = "Intalación de Bujes de Barra Estabilizadora ",
                },
                new TypeEstimate
                {
                    Name = "Instalación Terminales de Dirección",
                },
                new TypeEstimate
                {
                    Name = "Bujes de Barra Estabilizadora",
                },
                new TypeEstimate
                {
                    Name = "Montaje de Llantas ",
                },
                new TypeEstimate
                {
                    Name = "Insumos ",
                },
                new TypeEstimate
                {
                    Name = "Bomba Principal Embrague ",
                },
                new TypeEstimate
                {
                    Name = "Bomba Auxiliar Embrague ",
                },
                new TypeEstimate
                {
                    Name = "Empaque Carter",
                },
                new TypeEstimate
                {
                    Name = "Reten",
                },
                new TypeEstimate
                {
                    Name = "Revisión Cinta Airbag",
                },
                new TypeEstimate
                {
                    Name = "Tapones Direccionales Espejos ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Pito",
                },
                new TypeEstimate
                {
                    Name = "Revisión Alarma",
                },
                new TypeEstimate
                {
                    Name = "Revisión Salida Izq Cambio",
                },
                new TypeEstimate
                {
                    Name = "Empaque Base Filtro ",
                },
                new TypeEstimate
                {
                    Name = "Empaque Intercambiador",
                },
                new TypeEstimate
                {
                    Name = "Abrazaderas Metalicas",
                },
                new TypeEstimate
                {
                    Name = "Abrazaderas Presión",
                },
                new TypeEstimate
                {
                    Name = "Deposito de Dirección",
                },
                new TypeEstimate
                {
                    Name = "Aceite de Dirección ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Palanca Cambios",
                },
                new TypeEstimate
                {
                    Name = "Deposito Refrigerante ",
                },
                new TypeEstimate
                {
                    Name = "Tapa Deposito Refrigerante",
                },
                new TypeEstimate
                {
                    Name = "Termostato",
                },
                new TypeEstimate
                {
                    Name = "Liga Termostato",
                },
                new TypeEstimate
                {
                    Name = "Emblema",
                },
                new TypeEstimate
                {
                    Name = "Manija Puerta",
                },
                new TypeEstimate
                {
                    Name = "Arreglo Boton Baul",
                },
                new TypeEstimate
                {
                    Name = "Mantenimiento Electrico Exploradoras",
                },
                new TypeEstimate
                {
                    Name = "Cambio Escape",
                },
                new TypeEstimate
                {
                    Name = "Tapa Rines",
                },
                new TypeEstimate
                {
                    Name = "Pulir Farolas",
                },
                new TypeEstimate
                {
                    Name = "Amortiguadores tapa Baul",
                },
                new TypeEstimate
                {
                    Name = "Copelas Amortiguadores",
                },
                new TypeEstimate
                {
                    Name = "Luna Espejo ",
                },
                new TypeEstimate
                {
                    Name = "Tapon Bomper ",
                },
                new TypeEstimate
                {
                    Name = "Despinchar Llanta",
                },
                new TypeEstimate
                {
                    Name = "Tapones Culata ",
                },
                new TypeEstimate
                {
                    Name = "Juntas Multiple Admisión ",
                },
                new TypeEstimate
                {
                    Name = "Tapa Silla ",
                },
                new TypeEstimate
                {
                    Name = "Tornillos Protector ",
                },
                new TypeEstimate
                {
                    Name = "Pin Varilla Capo",
                },
                new TypeEstimate
                {
                    Name = "Selectora de Cambios ",
                },
                new TypeEstimate
                {
                    Name = "Cambio Presilenciador ",
                },
                new TypeEstimate
                {
                    Name = "Arreglo tapiceria Sillas",
                },
                new TypeEstimate
                {
                    Name = "Revisión Compresor",
                },
                new TypeEstimate
                {
                    Name = "Borne Bateria ",
                },
                new TypeEstimate
                {
                    Name = "Combustible",
                },
                new TypeEstimate
                {
                    Name = "Sensor de Reversa",
                },
                new TypeEstimate
                {
                    Name = "Tuercas Pernos ",
                },
                new TypeEstimate
                {
                    Name = "Enfriador de Aceite ",
                },
                new TypeEstimate
                {
                    Name = "Llanta de Repuesto ",
                },
                new TypeEstimate
                {
                    Name = "Servicio Prensa Bujes de Tijera ",
                },
                new TypeEstimate
                {
                    Name = "Extención Puerta ",
                },
                new TypeEstimate
                {
                    Name = "Pines Extención Puerta ",
                },
                new TypeEstimate
                {
                    Name = "Pines Paso Rueda y Salpicadera ",
                },
                new TypeEstimate
                {
                    Name = "Salpicadera Paso Rueda",
                },
                new TypeEstimate
                {
                    Name = "Ejes",
                },
                new TypeEstimate
                {
                    Name = "Mantenimiento Techo ",
                },
                new TypeEstimate
                {
                    Name = "Banco de Prueba ",
                },
                new TypeEstimate
                {
                    Name = "Copas de Seguridad",
                },
                new TypeEstimate
                {
                    Name = "Latoneria",
                },
                new TypeEstimate
                {
                    Name = "Pintura",
                }
            };
        }
        public static IEnumerable<TypeRequestAlert> GetDefaultTypeRequestAlert()
        {
            return new List<TypeRequestAlert>
            {
                new TypeRequestAlert
                {
                    RoleId = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    TypeRequestId = 1,
                    IsRead = true
                },
                new TypeRequestAlert
                {
                    RoleId = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    TypeRequestId = 2,
                    IsRead = true
                },
                new TypeRequestAlert
                {
                    RoleId = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    TypeRequestId = 3,
                    IsRead = true
                },
                new TypeRequestAlert
                {
                    RoleId = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    TypeRequestId = 4,
                    IsRead = true
                }
            };
        }
        public static IEnumerable<Rate> GetDefaultRates()
        {
            return new List<Rate>
            {
                new Rate
                {
                    ClassId = "01,21",
                    ModelMin = "2020",
                    ModelMax = "2022",
                    Zone = 1,
                    Percent = 0.0186M
                },
                new Rate
                {
                    ClassId = "01,21",
                    ModelMin = "2016",
                    ModelMax = "2019",
                    Zone = 1,
                    Percent = 0.0199M
                },
                new Rate
                {
                    ClassId = "01,21",
                    ModelMin = "2001",
                    ModelMax = "2015",
                    Zone = 1,
                    Percent = 0.0207M
                },
                new Rate
                {
                    ClassId = "06,08",
                    ModelMin = "2020",
                    ModelMax = "2022",
                    Zone = 1,
                    Percent = 0.0177M
                },
                new Rate
                {
                    ClassId = "06,08",
                    ModelMin = "2016",
                    ModelMax = "2019",
                    Zone = 1,
                    Percent = 0.0189M
                },
                new Rate
                {
                    ClassId = "06,08",
                    ModelMin = "2001",
                    ModelMax = "2015",
                    Zone = 1,
                    Percent = 0.0197M
                }
            };
        }

    }
}
