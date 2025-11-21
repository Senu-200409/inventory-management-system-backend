using InventoryPro.DataAccess;
using InventoryPro.Interfaces;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class ProductsController : Controller
    {
        //private IProducts _products;

        private readonly IProducts _products;

        //DAProducts DAProducts = new DAProducts();

        public ProductsController(IProducts products)
        {
            _products = products;
        }

        // GET: Products
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllProducts(ProductsRequestAPI requestAPI)
        {
            var result = _products.GetAllProducts(requestAPI);

            // Ensure we have a valid list
            if (result.StatusCode == 200 && result.ResultSet is List<ProductsModel> ProductList)
            {
                foreach (var Product in ProductList)
                {
                    // Build full URL for image preview
                    Product.IMAGEURL = Url.Action(
                        "PhotoPreview",
                        "Products",
                        new { ProductID = Product.ProductID },
                        Request.Url.Scheme
                    );
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetProductsByProductId(ProductsRequestAPI requestAPI)
        {
            var result = _products.GetProductsByProductId(requestAPI);

            if (result.StatusCode == 200 && result.ResultSet is List<ProductsModel> ProductList)
            {
                foreach (var Product in ProductList)
                {
                    Product.IMAGEURL = Url.Action(
                        "PhotoPreview",
                        "Products",
                        new { ProductID = Product.ProductID },
                        Request.Url.Scheme
                    );
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult AddProductsDetails(GetProductsModel addProducts)
        //{
        //    var result = _products.AddProductsDetails(addProducts);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult PutProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        //{
        //    Response res = _products.PutProductsDetails(requestAPI);

        //    if (res.StatusCode == 200 && res.ResultSet != null && file != null && file.ContentLength > 0)
        //    {
        //        string ProductID = ((dynamic)res.ResultSet).ProductID;
        //        string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";

        //        if (!Directory.Exists(folderPath))
        //            Directory.CreateDirectory(folderPath);

        //        string extension = Path.GetExtension(file.FileName).ToLower();
        //        string filePath = Path.Combine(folderPath, ProductID + extension);

        //        file.SaveAs(filePath);
        //    }

        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult PutProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        //{
        //    Response res = new Response();

        //    try
        //    {
        //        // Handle file upload
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            string productId = requestAPI.ProductID;
        //            string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";

        //            if (!Directory.Exists(folderPath))
        //                Directory.CreateDirectory(folderPath);

        //            string extension = Path.GetExtension(file.FileName).ToLower();
        //            string fileName = productId + extension;
        //            string filePath = Path.Combine(folderPath, fileName);

        //            file.SaveAs(filePath);

        //            // Store the relative path
        //            requestAPI.ProductImagePath = @"/bags/" + fileName;
        //        }

        //        // For testing - remove this when your data layer is ready
        //        res.StatusCode = 200;
        //        res.Result = "Product processed successfully";
        //        res.ResultSet = new
        //        {
        //            ProductID = requestAPI.ProductID,
        //            ProductName = requestAPI.ProductName,
        //            ImagePath = requestAPI.ProductImagePath,
        //            FileUploaded = file != null ? file.FileName : "No file"
        //        };

        //        // TODO: Uncomment when your data layer is ready
        //        // bool updateResult = dataLayer.UpdateProduct(requestAPI);
        //        // if (updateResult)
        //        // {
        //        //     List<ProductsModel> updatedProducts = dataLayer.GetAllProducts();
        //        //     res.StatusCode = 200;
        //        //     res.Result = "Product updated successfully";
        //        //     res.ResultSet = updatedProducts;
        //        // }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.StatusCode = 500;
        //        res.Result = "Error: " + ex.Message;
        //        res.ResultSet = null;
        //    }

        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public ActionResult PutProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        {
            Response res = new Response();
            DAProducts dataAccess = new DAProducts(); // Use your existing DAProducts class

            try
            {
                // Handle file upload FIRST, then update database with the path
                string imagePath = null;

                if (file != null && file.ContentLength > 0)
                {
                    string productId = requestAPI.ProductID;
                    string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
                    //string folderPath = @"C:\inetpub\wwwroot\InventoryBackend\Images";

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string extension = Path.GetExtension(file.FileName).ToLower();
                    string fileName = productId + extension;
                    string filePath = Path.Combine(folderPath, fileName);

                    file.SaveAs(filePath);

                    // Store the relative path for database
                    imagePath = @"/bags/" + fileName;
                    requestAPI.ProductImagePath = imagePath; // Update the request object
                }

                // Call your existing data access layer to update the product
                res = dataAccess.PutProductsDetails(requestAPI);

                // If update was successful, get the updated product list
                if (res.StatusCode == 200)
                {
                    Response allProductsResponse = dataAccess.GetAllProducts(requestAPI);
                    if (allProductsResponse.StatusCode == 200)
                    {
                        res.ResultSet = allProductsResponse.ResultSet; // Add the product list to response
                    }
                }
            }
            catch (Exception ex)
            {
                res.StatusCode = 500;
                res.Result = "Error: " + ex.Message;
                res.ResultSet = null;
            }

            return Json(res, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteProductsDetails(GetProductsModel addProducts)
        //{
        //    var result = _products.DeleteProductsDetails(addProducts);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult AddProductsDetails(GetProductsModel addProducts, HttpPostedFileBase productImage)
        //{
        //    if (productImage != null && productImage.ContentLength > 0)
        //    {
        //        // Create upload folder if not exists
        //        var uploadDir = Server.MapPath("~/uploads/products");
        //        if (!Directory.Exists(uploadDir))
        //        {
        //            Directory.CreateDirectory(uploadDir);
        //        }

        //        // Generate unique file name
        //        var fileName = "product_" + Guid.NewGuid() + System.IO.Path.GetExtension(productImage.FileName);
        //        var filePath = System.IO.Path.Combine(uploadDir, fileName);

        //        // Save file
        //        productImage.SaveAs(filePath);

        //        // Assign relative path to model
        //        addProducts.P_ProductImagePath = "/uploads/products/" + fileName;
        //    }

        //    var result = _products.AddProductsDetails(addProducts);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}


        //[HttpPost]
        //public ActionResult AddProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase productImage)
        //{
        //    if (productImage != null && productImage.ContentLength > 0)
        //    {
        //        // Hardcoded folder path
        //        var uploadDir = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";

        //        // Create folder if it doesn't exist
        //        if (!Directory.Exists(uploadDir))
        //        {
        //            Directory.CreateDirectory(uploadDir);
        //        }

        //        // Generate unique file name
        //        var fileName = "product_" + Guid.NewGuid() + System.IO.Path.GetExtension(productImage.FileName);
        //        var filePath = System.IO.Path.Combine(uploadDir, fileName);

        //        // Save file to hardcoded folder
        //        productImage.SaveAs(filePath);

        //        // Store full file path in DB
        //        requestAPI.ProductImagePath = filePath;
        //    }

        //    var result = _products.AddProductsDetails(requestAPI);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult AddProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        //{
        //    var ProductID = HttpContext.Items["ProductID"]?.ToString();
        //    requestAPI.ProductID = ProductID;
        //    Response res = _products.AddProductsDetails(requestAPI);
        //    if (res.StatusCode == 200 && file != null && file.ContentLength > 0)
        //    {
        //        string extension = Path.GetExtension(file.FileName)?.ToLower();
        //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".jfif" };
        //        if (!allowedExtensions.Contains(extension))
        //        {
        //            return Json(new { StatusCode = 400, Message = "Invalid image format" }, JsonRequestBehavior.AllowGet);
        //        }
        //        // :small_blue_diamond: Use your same path (no change)
        //        //string folderPath = @"D:\kusal\backend\PosSystem\BACKENDA\DS_POS\DS_POS_System_Backend\DSMartWeb\Images";
        //        //string folderPath = @"C:\inetpub\wwwroot\DSPOS_BACKEND\Images";
        //        string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
        //        if (!Directory.Exists(folderPath))
        //            Directory.CreateDirectory(folderPath);
        //        string newFileName = requestAPI.ProductID + extension;
        //        string newFilePath = Path.Combine(folderPath, newFileName);
        //        // :small_blue_diamond: Delete old files with same ProductCode (any extension)
        //        var oldFiles = Directory.GetFiles(folderPath, requestAPI.ProductID + ".*");
        //        foreach (var oldFile in oldFiles)
        //        {
        //            System.IO.File.Delete(oldFile);
        //        }
        //        // :small_blue_diamond: Save the new image
        //        file.SaveAs(newFilePath);
        //    }
        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult AddProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        //{

        //    var daProduct = new DAProducts();
        //    Response res = daProduct.AddProductsDetails(requestAPI);
        //    if (res.StatusCode == 200)
        //    {
        //        int productCode = ((dynamic)res.ResultSet).ProductCode;
        //        // Save image if uploaded
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            string extension = Path.GetExtension(file.FileName);
        //            string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
        //            //string folderPath = @"C:\inetpub\wwwroot\DSPOS_BACKEND\Images";
        //            //string folderPath = @"D:\kusal\backend\PosSystem\BACKENDA\DS_POS\DS_POS_System_Backend\DSMartWeb\Images";
        //            if (!Directory.Exists(folderPath))
        //                Directory.CreateDirectory(folderPath);
        //            string filePath = Path.Combine(folderPath, productCode + extension);
        //            file.SaveAs(filePath);
        //        }
        //    }
        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public ActionResult AddProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        //{
        //    Response res = _products.AddProductsDetails(requestAPI);

        //    if (res.StatusCode == 200 && file != null && file.ContentLength > 0)
        //    {
        //        string productId = ((dynamic)res.ResultSet).productId;
        //        string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";

        //        if (!Directory.Exists(folderPath))
        //            Directory.CreateDirectory(folderPath);

        //        string extension = Path.GetExtension(file.FileName).ToLower();
        //        string filePath = Path.Combine(folderPath, productId + extension);

        //        file.SaveAs(filePath);
        //    }

        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}
        [HttpPost]
        public ActionResult AddProductsDetails(ProductsRequestAPI requestAPI, HttpPostedFileBase file)
        {
            var daProduct = new DAProducts();
            Response res = daProduct.AddProductsDetails(requestAPI);

            if (res.StatusCode == 200)
            {
                string productId = ((dynamic)res.ResultSet).ProductCode.ToString();

                // DEBUG: Check what's happening with the file
                System.Diagnostics.Debug.WriteLine($"File is null: {file == null}");
                if (file != null)
                {
                    System.Diagnostics.Debug.WriteLine($"File name: {file.FileName}");
                    System.Diagnostics.Debug.WriteLine($"Content length: {file.ContentLength}");
                    System.Diagnostics.Debug.WriteLine($"Content type: {file.ContentType}");
                }

                if (file != null && file.ContentLength > 0)
                {
                    System.Diagnostics.Debug.WriteLine("Processing image upload...");

                    // Check file extension
                    string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                    string extension = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        return Json(new { StatusCode = 400, Message = "Invalid file type" }, JsonRequestBehavior.AllowGet);
                    }

                    string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
                    //string folderPath = @"C:\inetpub\wwwroot\InventoryBackend\Images";

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = productId + extension;
                    string filePath = Path.Combine(folderPath, fileName);

                    // 1. Save the physical file
                    file.SaveAs(filePath);

                    // 2. UPDATE THE DATABASE with the image path
                    string imagePathToSaveInDB = fileName;

                    // Create a request object for the update
                    var updateRequest = new ProductsRequestAPI
                    {
                        ProductID = productId, // Changed from Convert.ToInt32(productId) to just productId
                        ProductImagePath = imagePathToSaveInDB,
                        ProductName = requestAPI.ProductName,
                        CategoryID = requestAPI.CategoryID,
                        UnitID = requestAPI.UnitID,
                        UnitPrice = requestAPI.UnitPrice,
                        ReorderLevel = requestAPI.ReorderLevel,
                        Status = requestAPI.Status
                    };

                    Response updateRes = daProduct.PutProductsDetails(updateRequest);

                    if (updateRes.StatusCode == 200)
                    {
                        return Json(new
                        {
                            StatusCode = 200,
                            Message = "Product and image added successfully!",
                            ProductId = productId,
                            ImageSavedAs = fileName,
                            DatabaseUpdated = true
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new
                        {
                            StatusCode = 500,
                            Message = "Product saved but image path update failed",
                            ProductId = productId
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("No file uploaded or file is empty");
                    return Json(new
                    {
                        StatusCode = 200,
                        Message = "Product added successfully (no image uploaded)!",
                        ProductId = productId
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(res, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public ActionResult PhotoPreview(string ProductID)
        //{
        //    if (string.IsNullOrEmpty(ProductID))
        //        return new HttpNotFoundResult("Invalid Product Code");

        //    string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";

        //    string[] files = Directory.GetFiles(folderPath, ProductID + ".*");
        //    if (files.Length == 0)
        //        return new HttpNotFoundResult("Image not found");

        //    string filePath = files[0];
        //    string ext = Path.GetExtension(filePath).ToLower();
        //    string mimeType = "image/jpeg";

        //    if (ext == ".png") mimeType = "image/png";
        //    else if (ext == ".gif") mimeType = "image/gif";

        //    var stream = System.IO.File.OpenRead(filePath);
        //    return File(stream, mimeType);
        //}

        [HttpGet]
        public ActionResult PhotoPreview(string ProductID)
        {
            try
            {
                // Debug logging
                System.Diagnostics.Debug.WriteLine($"PhotoPreview called with ProductID: {ProductID}");

                if (string.IsNullOrEmpty(ProductID))
                {
                    System.Diagnostics.Debug.WriteLine("ProductID is null or empty");
                    return HttpNotFound("Product ID is required");
                }

                string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
                //string folderPath = @"C:\inetpub\wwwroot\InventoryBackend\Images";

                // Check if folder exists
                if (!Directory.Exists(folderPath))
                {
                    System.Diagnostics.Debug.WriteLine($"Folder not found: {folderPath}");
                    return HttpNotFound("Image directory not found");
                }

                // Debug: List all files in folder
                var allFiles = Directory.GetFiles(folderPath);
                System.Diagnostics.Debug.WriteLine($"All files in folder: {string.Join(", ", allFiles.Select(Path.GetFileName))}");

                // Look for files matching the ProductID pattern
                string[] files = Directory.GetFiles(folderPath, ProductID + ".*");
                System.Diagnostics.Debug.WriteLine($"Found {files.Length} files for ProductID: {ProductID}");

                if (files.Length == 0)
                {
                    System.Diagnostics.Debug.WriteLine($"No image found for ProductID: {ProductID}");
                    return HttpNotFound($"Image not found for product: {ProductID}");
                }

                string filePath = files[0];
                System.Diagnostics.Debug.WriteLine($"Using file: {filePath}");

                // Check if file exists and is accessible
                if (!System.IO.File.Exists(filePath))
                {
                    System.Diagnostics.Debug.WriteLine($"File doesn't exist: {filePath}");
                    return HttpNotFound("Image file not found");
                }

                string ext = Path.GetExtension(filePath).ToLower();
                string mimeType = GetMimeType(ext);

                // Read file as byte array and return
                byte[] imageBytes = System.IO.File.ReadAllBytes(filePath);
                System.Diagnostics.Debug.WriteLine($"Successfully loaded image, size: {imageBytes.Length} bytes");

                return File(imageBytes, mimeType);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in PhotoPreview: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return HttpNotFound($"Error loading image: {ex.Message}");
            }
        }

        private string GetMimeType(string extension)
        {
            switch (extension.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".bmp":
                    return "image/bmp";
                case ".webp":
                    return "image/webp";
                default:
                    return "application/octet-stream";
            }
        }

        [HttpGet]
        public ActionResult TestImagePath(string ProductID = "1")
        {
            string folderPath = @"C:\Users\senul\Desktop\Office Assignment\As 06(Inventory)\bags";
            //string folderPath = @"C:\inetpub\wwwroot\InventoryBackend\Images";
            bool folderExists = Directory.Exists(folderPath);

            var result = new
            {
                ProductID = ProductID,
                FolderExists = folderExists,
                FolderPath = folderPath,
                AllFiles = folderExists ? Directory.GetFiles(folderPath).Select(f => new {
                    FileName = Path.GetFileName(f),
                    FileSize = new FileInfo(f).Length,
                    Extension = Path.GetExtension(f)
                }) : null,
                MatchingFiles = folderExists ? Directory.GetFiles(folderPath, ProductID + ".*").Select(f => Path.GetFileName(f)) : null
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
