# Homologación de endpoints para el sitio web (pentest H-03)

El sitio deja de llamar a MasterServices y a la Línea Ética; ahora llama a Carfiao Inventory API, que agrega la `x-api-key` en el servidor. Los parámetros, el body y el JSON de respuesta no cambian.

**Base nueva:** `VITE_INVENTORY_API_URL` (ya termina en `/api`).

## MasterServices (todos GET)

Base actual: `VITE_SELECTS_API_URL`.

| Función del front | Endpoint actual | Endpoint nuevo |
|---|---|---|
| getIdentificationTypes | /IdentificationType | /MasterServices/IdentificationType |
| getDepartments | /Department | /MasterServices/Department |
| getMunicipalities | /Municipality | /MasterServices/Municipality |
| getMunicipalitiesByDepartmentId | /Municipality?departamentId= | /MasterServices/Municipality?departamentId= |
| getOccupations | /Occupation | /MasterServices/Occupation |
| getMaritalStatus | /MaritalStatus | /MasterServices/MaritalStatus |
| getResidenceTypes | /ResidenceType | /MasterServices/ResidenceType |
| getProfessions | /Profession | /MasterServices/Profession |
| getContractTypes | /ContractType | /MasterServices/ContractType |
| getInternationalBusinessTypes | /InternationalBusiness | /MasterServices/InternationalBusiness |
| getAccountTypes | /AccountType | /MasterServices/AccountType |
| getGoodTypes | /GoodType | /MasterServices/GoodType |
| getInitialPaymentOrigins | /InitialPaymentOrigin | /MasterServices/InitialPaymentOrigin |
| getEconomicSectors | /EconomicSector | /MasterServices/EconomicSector |
| getEconomicClasses | /EconomicClass?economicSectorId= | /MasterServices/EconomicClass?economicSectorId= |
| getBrands | /VehicleBrand | /MasterServices/VehicleBrand |
| getClassesByBrandId | /VehicleClass?brandId= | /MasterServices/VehicleClass?brandId= |
| getLinesByBrandIdAndClassId | /VehicleType/{classId}/{brandId} | /MasterServices/VehicleType/{classId}/{brandId} |
| getModelsByLineId | /VehicleModel/{lineId} | /MasterServices/VehicleModel/{lineId} |
| getFasecolda | /VehicleType/{fasecoldaCode} | /MasterServices/VehicleType/{fasecoldaCode} |

## Línea Ética

Base actual: `VITE_ETHICAL_URL`.

| Función del front | Verbo | Endpoint actual | Endpoint nuevo |
|---|---|---|---|
| getReportTypes | GET | /api/EthicsHotline/reportTypes | /EthicsHotline/reportTypes |
| getComplainantTypes | GET | /api/EthicsHotline/complainantTypes | /EthicsHotline/complainantTypes |
| getDepartamentsEthical | GET | /api/EthicsHotline/consultDepartments | /EthicsHotline/consultDepartments |
| getCityEthical | GET | /api/EthicsHotline/checkCities/{city} | /EthicsHotline/checkCities/{city} |
| postReport | POST | /api/EthicsHotline/report | /EthicsHotline/report |

## Cambios que debe hacer el front

- Quitar el header `x-api-key` y las variables `VITE_SELECTS_API_URL`, `VITE_SELECTS_API_TOKEN`, `VITE_ETHICAL_URL` y `VITE_ETHICAL_KEY` (también del `.env.example`).
- Mantener `VITE_ETHICAL_COMPANY_ID`: no es secreto y sigue viajando en el body.
- Línea Ética: usar una instancia de axios sin interceptores (no `inventoryApi`), para no adjuntar el JWT del usuario a una denuncia anónima.
- Manejar las respuestas nuevas:

| Código | Significado |
|---|---|
| 400 | Parámetro o body no válido |
| 429 | Demasiadas peticiones (catálogos: 300 por minuto; denuncias: 5 cada 10 minutos, por IP) |
| 502 | La API externa no respondió o rechazó la clave del servidor |
| 503 | Falta la configuración en `P.Configurations` |
