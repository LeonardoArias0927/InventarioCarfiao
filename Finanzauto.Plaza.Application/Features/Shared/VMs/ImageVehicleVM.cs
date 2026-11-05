using Finanzauto.Plaza.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Image = Finanzauto.Plaza.Domain.Image;
using Img = System.Drawing.Image;

namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class ImageVehicleVM
    {
        public int AmoundUploaded { get; set; } // cantidad de imagenes cargadas
        public bool StatusUpload { get; set; }
        public List<Image> Images { get; set; }

        public async Task<List<Image>> SaveFile(List<IFormFile> files, string Folder, string[] supportedTypes, int maxLength, string[] resolutionImg)
        {
            List<Image> images = new List<Image>();
            try
            {
                string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, Folder));
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                int count = 1;
                foreach (IFormFile file in files)
                {
                    if (file.Length > 0)
                    {
                        var fileName = GetFileName(file);
                        var TypeVehicles = Folder == "ImagesVehicle" ? true : false;
                        var validationFile = ValidateUpload(file, fileName,supportedTypes, maxLength,resolutionImg, TypeVehicles);
                        if (validationFile.Item1)
                        {
                            string route = Path.GetFullPath(path + $"\\{fileName.Item1}");
                            using (var stream = new FileStream(route, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                                stream.Dispose();
                            }
                        }
                        else
                            throw new BadRequestException(validationFile.Item2);

                        Image image = new Image()
                        {
                            Name = fileName.Item1,
                            TypeFile = fileName.Item2,
                            Order = count
                        };

                        images.Add(image);
                        count++;
                    }
                    else
                    {
                        return new List<Image>();
                    }
                }
                return images;
            }
            catch (BadRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BadRequestException("No fue posible guardar la imagen.", ex);
            }
        }

        private Tuple<bool, string> ValidateUpload(IFormFile file, Tuple<string, string> fileName, string[] supportedTypes,int maxLength, string[] resolutionImg, bool TypeVehicles)
        {
            try
            {
                if (TypeVehicles)
                {
                    using (var image = Img.FromStream(file.OpenReadStream()))
                    {
                        if (image.Width < Int32.Parse(resolutionImg[0]))
                            return new Tuple<bool, string>(false, $"La resolución de la imagen debe ser superior a {resolutionImg[0]}x{resolutionImg[1]}. Resolución actual {image.Width}x{image.Height} ");

                        if (image.Height < Int32.Parse(resolutionImg[1]))
                            return new Tuple<bool, string>(false, $"La resolución de la imagen debe ser superior a {resolutionImg[0]}x{resolutionImg[1]}. Resolución actual {image.Width}x{image.Height} ");
                    }
                }

                if (!supportedTypes.Contains(fileName.Item2.ToLower()))
                    return new Tuple<bool, string>(false, $"La extensión ({fileName.Item2.ToLower()}) no es válida. Extensiones permitidas: {string.Join(", ", supportedTypes)}.");

                if (!supportedTypes.Contains(file.ContentType.Split("/")[1]))
                    return new Tuple<bool, string>(false, $"El tipo de archivo ({file.ContentType}) no es válido. Tipos permitidos: {string.Join(", ", supportedTypes.Select(t => $"image/{t}"))}.");

                if (file.Length > maxLength)
                    return new Tuple<bool, string>(false, $"El archivo supera el tamaño permitido. Tamaño máximo: {maxLength / 1048576d:0.#} MB. Tamaño actual: {file.Length / 1048576d:0.#} MB.");

                return new Tuple<bool, string>(true, "OK");
            }
            catch (Exception ex)
            {
                throw new BadRequestException("Ha ocurrido un error al intentar validar el archivo.", ex);
            }
        }

        public Tuple<string, string> GetFileName(IFormFile file)
        {
            int splitCount = file.FileName.Split(".").Count();
            string fileExtension = file.FileName.Split('.')[splitCount - 1];
            string fileName = Guid.NewGuid().ToString() + "." + fileExtension;
            return new Tuple<string, string>(fileName, fileExtension);
        }

        public bool DeleteFiles(Image[] images, string Folder)
        {
            try
            {
                foreach (var image in images)
                {
                    string path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, Folder));
                    string route = Path.Combine(path, image.Name);
                    if (File.Exists(route))
                        using (var stream = File.Open(route, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                        {
                            stream.Dispose();
                            stream.Flush();
                            if (File.Exists(route))
                                File.Delete(route);

                        }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
