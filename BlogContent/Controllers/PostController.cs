using BlogContent.Data;
using BlogContent.Models;
using BlogContent.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Buffers.Text;
using System.Net.Mail;
using System.Security.Cryptography;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace BlogContent.Controllers
{

    // [Authorize]// this is you insert this is program.cs // pattern: "{controller=post}/{action=index}/{id?}"); don't go
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowedExtension = { ".jpg", ".jpeg", ".png" };
        public PostController(AppDbContext content, IWebHostEnvironment webHostEnvironment)
        {
            _context = content;
            _webHostEnvironment = webHostEnvironment;


        }


        [HttpGet]
        //     [AllowAnonymous]//this is you permit this look at 
        ////this asp-route-categoryId is the same int?categoryId
        public IActionResult Index(int? categoryId)
        {
            var postQuery = _context.Posts.Include(p => p.PostCategory).AsQueryable();


            if (categoryId.HasValue)
            {
                postQuery = postQuery.Where(p => p.CategoryId == categoryId);

            }

            var posts = postQuery.ToList();                       //this is AppDbContent database table Categories
            ViewBag.Categories = _context.Categories.ToList();
            return View(posts);
        }




        [HttpGet]
        // [Authorize]//this you insert if url path is change so I use prgram.cs you write ->look up program.cs
        //deId you name give you want to Details.cshtml give asp-rout-deId
        public async Task<IActionResult> Details(int? deId)
        {
            if (deId is null)
            {
                return NotFound();
            }
            var post = _context.Posts.Include(d => d.PostCategory).Include(p => p.PostComments).FirstOrDefault(p => p.PostId == deId);
            if (post is null)
            {
                return NotFound();
            }

            return View(post);
        }






        [HttpGet]

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var postviewModel = new PostViewModel();

            postviewModel.PostviewCategories = _context.Categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName,//uI show

            }).ToList();
            //return model to .cshtml 



            return View(postviewModel);
        }


        //            ModelState.IsValid is a boolean property:

        //            true → All form data passed validation.

        //false → Some data did not pass validation.

        //Validation happens based on attributes in your model, like[Required], [MaxLength], [Range], [EmailAddress], etc.

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(PostViewModel requestPostViewModel)
        {
            // Check if the submitted form data is valid based on model attributes
            if (ModelState.IsValid)// [ValidateNever] insert this is true-> Skip validation completely
            {
                // Get the file extension of the uploaded image and convert it to lowercase
                var inputFileExtension = Path.GetExtension(requestPostViewModel.PostviewFeatureImage.FileName).ToLower();

                // Check if the file extension is allowed
                bool isAllowed = _allowedExtension.Contains(inputFileExtension);
                if (!isAllowed)
                {
                    // Add an error to ModelState to display in the view
                    ModelState.AddModelError("", "Invalid Image Format. Allowed formats are .jpg, .jpeg, .png");
                    return View(requestPostViewModel);
                }

                // Upload the file and set the path to the Post model
                requestPostViewModel.Postview.PostFeatureImagePath =
                    await UploadFileToFolder(requestPostViewModel.PostviewFeatureImage);

                // Add the post to the database context and save changes
                _context.Posts.Add(requestPostViewModel.Postview);
                await _context.SaveChangesAsync();

                // Redirect to Index page after successful creation
                return RedirectToAction("Index");
            }

            // If validation fails, reload categories for the dropdown
            requestPostViewModel.PostviewCategories = _context.Categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName,//uI show

            }).ToList();


            // If model validation fails, return the same view with validation errors
            return View(requestPostViewModel);
        }

        [Authorize]
        public JsonResult AddComment([FromBody] Comment requestComment)
        {
            requestComment.CommentDate = DateTime.Now;
            _context.Comments.Add(requestComment);
            _context.SaveChanges();

            return Json(new
            {
                username = requestComment.CommentUserName,
                commentDate = requestComment.CommentDate.ToString("MMMM dd,yyyy"),
                content = requestComment.CommentContent
            });
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var postFromDb = await _context.Posts.FirstOrDefaultAsync(p => p.PostId == id);
            if (postFromDb == null)
            {
                return NotFound();
            }
            return View(postFromDb);
        }



        [ActionName("hello")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            var postFromDb = await _context.Posts
                .FirstOrDefaultAsync(p => p.PostId == id);

            if (postFromDb == null)
            {
                return NotFound();
            }

            // DELETE IMAGE IF EXISTS
            if (!string.IsNullOrEmpty(postFromDb.PostFeatureImagePath))
            {
                var existingFilePath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "Images",
                    Path.GetFileName(postFromDb.PostFeatureImagePath)
                );

                if (System.IO.File.Exists(existingFilePath))
                {
                    System.IO.File.Delete(existingFilePath);
                }
            }

            _context.Posts.Remove(postFromDb);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DetailEdit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }
            var postEdit = await _context.Posts.FirstOrDefaultAsync(a => a.PostId == id);
            if (postEdit is null)
            {
                return NotFound();
            }

            EditViewModel editViewModel = new EditViewModel
            {

                EditPost = postEdit,
                EditCategories = _context.Categories.Select(c =>

                new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName,
                }
         ).ToList()
            };

            return View(editViewModel);
        }
        public async Task<IActionResult> DetailEdit(EditViewModel editViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(editViewModel);

            }                                                                       //this is EditViewModel ka EditPost ka Post class ka PostId 
            var postFromdb = await _context.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.PostId == editViewModel.EditPost.PostId);
            if (postFromdb is null)
            {
                return NotFound();
            }
            if (editViewModel.EditFeatureImage != null)
            {
                var inputFileExtension = Path.GetExtension(editViewModel.EditFeatureImage.FileName).ToLower();
                bool isAllowed = _allowedExtension.Contains(inputFileExtension);
                if (!isAllowed)
                {
                    ModelState.AddModelError("", "Invalid Image Format.Allowed Format are .jpg,.jpeg,.png");
                    return View(editViewModel);
                }
                var existingFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "Images", Path.GetFileName(postFromdb.PostFeatureImagePath
                    ));
                if (System.IO.File.Exists(existingFilePath))
                {
                    System.IO.File.Delete(existingFilePath);
                }
                editViewModel.EditPost.PostFeatureImagePath = await UploadFileToFolder
                    (editViewModel.EditFeatureImage);
            }
            else
            {
                editViewModel.EditPost.PostFeatureImagePath = postFromdb.PostFeatureImagePath;
            }
            _context.Posts.Update(editViewModel.EditPost);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<String> UploadFileToFolder(IFormFile file)
        {
            var inputFileExtension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + inputFileExtension;
            var wwwRootPath = _webHostEnvironment.WebRootPath;
            var imagesFolderPath = Path.Combine(wwwRootPath, "images");
            if (!Directory.Exists(imagesFolderPath))
            {
                Directory.CreateDirectory(imagesFolderPath);
            }
            var filePath = Path.Combine(imagesFolderPath, fileName);

            try
            {
                await using (var filestream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(filestream);//upload file I folder images copy insert
                }
            }
            catch (Exception ex)
            {
                return "Error Uploading Images:" + ex.Message;
            }
            return "/images/" + fileName;
        }

        public IActionResult AddCategory()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> AddCategory(CategoryViewModel categoryViewModel)
        {
            if (ModelState.IsValid)
            {
                var categoryAdd = new Category
                {
                    CategoryId = categoryViewModel.cid,
                    CategoryName = categoryViewModel.categoryName
                };
                _context.Categories.Add(categoryAdd);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Post");
            }
            return View(categoryViewModel);
        }

        [HttpGet]
        public IActionResult EditCategory(int Edit_id)
        {
            var cat = _context.Categories.Find(Edit_id);
            if (cat == null)
            {
                return NotFound();
            }
            var category = new CategoryViewModel
            {
                cid = cat.CategoryId,
                categoryName = cat.CategoryName,
            };
            return View(category);
        }
        [HttpPost]
        public async Task<IActionResult> EditCategory(CategoryViewModel categoryView)
        {
            if (ModelState.IsValid)
            {
                var edit = await _context.Categories.FindAsync(categoryView.cid);

                if (edit == null)
                {
                    return NotFound();
                }
                edit.CategoryName = categoryView.categoryName;
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Post");

            }
            return View(categoryView);
        }






        // this is delete 
        // GET: Show delete confirmation
        [HttpGet]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(p => p.CategoryId == id);

            if (category == null)
                return NotFound();

            return View(category); // View shows "Do you want to delete?"
        }

        // POST: Actually delete the category
        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(p => p.CategoryId == id);

            if (category == null)
                return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }








    }



}
     

