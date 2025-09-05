using Microsoft.Ajax.Utilities;
using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace School_Management.Controllers
{
    public class LibraryController : Controller
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();

        public ActionResult LibraryDashboard()
        {
            var libraries = db.LibraryBooks.ToList()
                .Where(l => int.TryParse(l.quantity, out _))
                .ToList();


            var totalBooks = libraries
                .Sum(l => int.Parse(l.quantity));


            var issuedBooksCount = db.BookIssues
                .Where(b => b.Is_Returned == false)
                .GroupBy(b => b.Book_Id)
                .Select(g => new
                {
                    BookId = g.Key,
                    IssuedCount = g.Count()
                }).ToList();


            var totalIssuedBooks = issuedBooksCount.Sum(x => x.IssuedCount);


            var totalAvailableBooks = libraries
      .Sum(l => int.Parse(l.quantity));


            var returnedBooksCount = db.BookIssues.Count(b => b.Is_Returned == true);
            int userId = Convert.ToInt32(Session["UserId"]);

            var assignedPages = db.AssignPages
                .Include(ap => ap.SMSPage)
                .Where(ap => ap.UserId == userId)
                .Select(ap => ap.SMSPage)
                .ToList();

            ViewBag.AssignedPages = assignedPages;

            var today = DateTime.Today;
            var issuedTodayCount = db.BookIssues.Count(b => DbFunctions.TruncateTime(b.Issue_Date) == today);
            var expectedReturnCount = db.BookIssues.Count(b => DbFunctions.TruncateTime(b.Return_Date) == today);
            var circulationCount = db.BookIssues.Count(b => b.Is_Returned == false);
            var totalMagazines = db.LibraryBooks.Count(l => l.Type == "Magazine");


            var recentIssuedBooks = db.BookIssues
                .Where(b => b.Is_Returned == false)
                .OrderByDescending(b => b.Issue_Date)
                .Take(9)
                .Select(b => new
                {
                    b.Name,
                    b.Class,
                    b.Section,
                    b.Issue_Date
                })
                .ToList();


            var model = new LibraryDashboardViewModel
            {
                TotalBooks = totalBooks,
                IssuedTodayCount = issuedTodayCount,
                ExpectedReturnCount = expectedReturnCount,
                CirculationCount = circulationCount,
                TotalMagazines = totalMagazines,
                AvailableBooksCount = totalAvailableBooks,
                IssuedBooksCount = totalIssuedBooks,
                ReturnedBooksCount = returnedBooksCount,

                RecentIssuedStudents = recentIssuedBooks.Select(r => new RecentlyIssuedStudent
                {
                    StudentName = r.Name,
                    Class = r.Class,
                    Section = r.Section,
                    IssueDate = r.Issue_Date.Value
                }).ToList()
            };

            return View(model);
        }

        public ActionResult Dashboard()
        {

            return View();
        }

        public ActionResult LibrarianProfile()
        {
            if (Session["UserId"] == null || Session["UserRole"] == null || Session["UserRole"].ToString() != "Librarian")
            {
                return RedirectToAction("Login", "Home");
            }

            string userId = Session["UserId"].ToString();

            using (var db = new SchoolManagementEntities())
            {
                var teacher = db.TchngStfDetails
                                .FirstOrDefault(t => t.idKey.ToString() == userId);

                if (teacher == null)
                {
                    return HttpNotFound();
                }
                string formattedDob = teacher.dob?.ToString("dd-MM-yyyy");

                ViewBag.FormattedDob = formattedDob;

                return View(teacher);
            }
        }

        [HttpPost]
        public ActionResult UploadTeacherDocuments(HttpPostedFileBase PhotoFile, HttpPostedFileBase SignFile)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == userId);

            if (teacher == null)
            {
                return HttpNotFound();
            }

            string uploadRoot = Server.MapPath("~/TeacherDocuments/");
            string doc1Folder = Path.Combine(uploadRoot, "Doc1");
            string doc2Folder = Path.Combine(uploadRoot, "Doc2");

            if (!Directory.Exists(doc1Folder)) Directory.CreateDirectory(doc1Folder);
            if (!Directory.Exists(doc2Folder)) Directory.CreateDirectory(doc2Folder);

            if (PhotoFile != null && PhotoFile.ContentLength > 0)
            {
                if (PhotoFile.ContentLength > 1048576)
                {
                    TempData["Msg"] = "Photo size must be less than or equal to 1MB.";
                    return RedirectToAction("LibrarianProfile");
                }

                string photoPath = Path.Combine(doc1Folder, userId + "_photo" + Path.GetExtension(PhotoFile.FileName));
                PhotoFile.SaveAs(photoPath);
                teacher.photo_path = "/TeacherDocuments/Doc1/" + Path.GetFileName(photoPath);
            }

            if (SignFile != null && SignFile.ContentLength > 0)
            {
                if (SignFile.ContentLength > 1048576)
                {
                    TempData["Msg"] = "Signature size must be less than or equal to 1MB.";
                    return RedirectToAction("LibrarianProfile");
                }

                string signPath = Path.Combine(doc2Folder, userId + "_sign" + Path.GetExtension(SignFile.FileName));
                SignFile.SaveAs(signPath);
                teacher.sign_path = "/TeacherDocuments/Doc2/" + Path.GetFileName(signPath);
            }

            db.SaveChanges();
            TempData["Msg"] = "Documents uploaded successfully.";
            return RedirectToAction("LibrarianProfile");
        }

        public ActionResult AddNewBook()
        {
            return View();
        }

        public ActionResult GetBookList()
        {
            var books = db.LibraryBooks
                          .Where(b => b.IsDeleted == false)
                          .Select(b => new
                          {
                              b.BookId,
                              b.Name,
                              b.Type,
                              b.Category,
                              b.Author,
                              b.quantity
                          }).ToList();

            return Json(books, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetBookDetails(int bookId)
        {
            var book = db.LibraryBooks
                         .Where(b => b.BookId == bookId && b.IsDeleted == false)
                         .Select(b => new
                         {
                             b.BookId,
                             b.Type,
                             b.Category,
                             b.Barcode,
                             b.Name,
                             b.Author,
                             b.Publisher,
                             b.ISBN10,
                             b.ISBN13,
                             b.AccessionNo,
                             AccessionDate = b.AccessionDate,
                             b.TotalPages,
                             b.YearOfPublication,
                             b.Status,
                             b.OnlineURL,
                             b.quantity,
                             b.StorageHint,
                             b.Remarks,
                             b.Issuable,
                             b.CoverPhoto
                         })
                         .FirstOrDefault();

            if (book == null)
            {
                return Json(new { success = false, message = "Book not found" }, JsonRequestBehavior.AllowGet);
            }

            return Json(book, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GenerateAccessionNumber()
        {
            string accessionNumber;
            bool exists;
            int attempts = 0;
            const int maxAttempts = 10;

            do
            {
                accessionNumber = "ACC" + DateTime.Now.ToString("yyyyMMdd") + new Random().Next(1000, 9999);
                exists = db.LibraryBooks.Any(b => b.AccessionNo == accessionNumber && b.IsDeleted == false);
                attempts++;
            } while (exists && attempts < maxAttempts);

            if (exists)
            {
                return Json(new { success = false, message = "Could not generate unique accession number" }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = true, accessionNumber = accessionNumber }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddNewBook(LibraryBook model, HttpPostedFileBase CoverPhoto)
        {
            if (ModelState.IsValid)
            {
                bool isUpdate = model.BookId > 0;
                LibraryBook book;

                if (isUpdate)
                {
                    book = db.LibraryBooks.FirstOrDefault(b => b.BookId == model.BookId && b.IsDeleted == false);
                    if (book == null)
                    {
                        return Json(new { success = false, message = "Book not found" });
                    }
                }
                else
                {
                    book = new LibraryBook();
                    if (db.LibraryBooks.Any(b => b.AccessionNo == model.AccessionNo && b.IsDeleted == false))
                    {
                        return Json(new { success = false, message = "Accession number already exists" });
                    }
                }

                if (CoverPhoto != null && CoverPhoto.ContentLength > 0)
                {
                    var fileExtension = Path.GetExtension(CoverPhoto.FileName);
                    var fileName = model.Name.Replace(" ", "_") + fileExtension;
                    var filePath = Path.Combine(Server.MapPath("../Attachments/BookCoverImage/"), fileName);
                    CoverPhoto.SaveAs(filePath);
                    model.CoverPhoto = "BookCoverImage/" + fileName;
                }
                else if (!isUpdate)
                {
                    model.CoverPhoto = null;
                }

                book.Type = model.Type;
                book.Category = model.Category;
                book.Barcode = model.Barcode;
                book.Name = model.Name;
                book.Author = model.Author;
                book.Publisher = model.Publisher;
                book.ISBN10 = model.ISBN10;
                book.ISBN13 = model.ISBN13;
                book.AccessionNo = model.AccessionNo;
                book.AccessionDate = model.AccessionDate;
                book.TotalPages = model.TotalPages;
                book.YearOfPublication = model.YearOfPublication;
                book.Status = Request.Form["Status"];
                book.OnlineURL = model.OnlineURL;
                book.quantity = model.quantity;
                book.StorageHint = model.StorageHint;
                book.Remarks = model.Remarks;
                book.Issuable = model.Issuable;
                book.IsDeleted = false;

                if (!isUpdate)
                {
                    book.CreateDate = DateTime.Now;
                    db.LibraryBooks.Add(book);
                }

                db.SaveChanges();

                return Json(new { success = true, bookId = book.BookId, isUpdate = isUpdate, message = isUpdate ? "Book updated successfully" : "Book added successfully" });
            }

            return Json(new { success = false, message = "Invalid data provided" });
        }

        [HttpPost]
        public ActionResult DeleteBook(int bookId)
        {
            var book = db.LibraryBooks.FirstOrDefault(b => b.BookId == bookId);

            if (book != null)
            {
                book.IsDeleted = true;
                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Book not found" });
        }

        public ActionResult BookList()
        {
            var books = db.LibraryBooks.Where(b => b.IsDeleted == false).ToList();
            return View(books);
        }

        [HttpPost]
        public JsonResult GetSectionsByClassName(string className)
        {
            var sections = db.AddSections
                .Where(s => s.ClassName == className)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections);
        }
        public ActionResult SingleIssue(string className, string searchTerm, int page = 1)
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId",
                "ClassName"
            );

            string defaultImagePath = Url.Content("~/Content/assets/img/passport.png");
            ViewBag.StudentPhoto = defaultImagePath;

            List<IssuedBookDTO> issuedBooks = new List<IssuedBookDTO>();
            ViewBag.PagedBooks = issuedBooks;

            if (!string.IsNullOrEmpty(className) && !string.IsNullOrEmpty(searchTerm))
            {
                var studentDetails = db.StuAdmissions
                    .Where(s => s.Class == className.ToString() &&
                                (s.roll_no.Contains(searchTerm) ||
                                 s.mobileno.Contains(searchTerm) ||
                                 s.Name.Contains(searchTerm)))
                    .FirstOrDefault();
                ViewBag.ClassName = className;
                ViewBag.SearchTerm = searchTerm;

                if (studentDetails != null)
                {
                    ViewBag.StudentName = studentDetails.Name;
                    ViewBag.StudentClass = studentDetails.Class;
                    ViewBag.StudentSection = studentDetails.section;
                    ViewBag.StudentAddress = studentDetails.CAdd;
                    ViewBag.StudentPhone = studentDetails.mobileno;
                    ViewBag.StudentId = studentDetails.roll_no;

                    issuedBooks = db.BookIssues
                                    .Where(b => b.RollNo == studentDetails.roll_no)
                                    .Join(db.LibraryBooks,
                                          bookIssue => bookIssue.Book_Id,
                                          LibraryBooks => LibraryBooks.BookId,
                                          (bookIssue, LibraryBooks) => new IssuedBookDTO
                                          {
                                              BookName = LibraryBooks.Name,
                                              Issue_Date = bookIssue.Issue_Date,
                                              Due_Date = bookIssue.Due_Date,
                                              Return_Date = bookIssue.Return_Date
                                          })
                                    .OrderByDescending(b => b.Issue_Date)
                                    .ToList();

                    string studentImage = string.IsNullOrEmpty(studentDetails.StudentPhoto)
                           ? defaultImagePath
                           : "../" + studentDetails.StudentPhoto;
                    ViewBag.StudentPhoto = studentImage;

                    int pageSize = 5;
                    int totalItems = issuedBooks.Count;
                    int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                    var pagedBooks = issuedBooks.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = totalPages;
                    ViewBag.PagedBooks = pagedBooks;
                }
                else
                {
                    ViewBag.ErrorMessage = "We couldn’t find a student with that name or roll number in this class.";
                }
            }

            return View();
        }
        public JsonResult SearchBooks(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm) || searchTerm.Length < 3)
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            var books = db.LibraryBooks
                .Where(b => b.Name.Contains(searchTerm) ||
                            b.Author.Contains(searchTerm) ||
                            b.BookId.ToString().Contains(searchTerm))
                .Distinct()
                .Select(b => new
                {
                    b.BookId,
                    b.Name,
                    b.Author,
                    b.Publisher,
                    b.Type
                })
                .ToList();

            return Json(books, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult singleIssue(string bookId, string memberId, string issueDate, string returnDate, string memberName, string memberClass, string memberSection)
        {
            if (string.IsNullOrEmpty(bookId) || string.IsNullOrEmpty(memberId))
            {
                return Json(new { success = false, message = "Invalid data." });
            }

            if (!int.TryParse(bookId, out int bookIdInt))
            {
                return Json(new { success = false, message = "Invalid book ID." });
            }

            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == memberId);
            var book = db.LibraryBooks.FirstOrDefault(b => b.BookId == bookIdInt);

            if (student != null && book != null)
            {
                if (book.Status != "Available")
                {
                    return Json(new { success = false, message = "This book is out of stock." });
                }

                if (book.Issuable == false)
                {
                    return Json(new { success = false, message = "This book is not issuable." });
                }

                if (!int.TryParse(book.quantity, out int currentQuantity) || currentQuantity <= 0)
                {
                    return Json(new { success = false, message = "The book is out of stock." });
                }

                var bookIssue = new BookIssue
                {
                    Book_Id = bookIdInt,
                    RollNo = student.roll_no,
                    Issue_Date = DateTime.Parse(issueDate),
                    Due_Date = DateTime.Parse(returnDate),
                    Is_Returned = false,
                    is_Reissued = false,
                    CreateDate = DateTime.Now,
                    Name = memberName,
                    Class = memberClass,
                    Section = memberSection
                };

                currentQuantity--;
                book.quantity = currentQuantity.ToString();
                book.ModDate = DateTime.Now;

                if (currentQuantity == 0)
                {
                    book.Status = "Out of Stock";
                }

                db.BookIssues.Add(bookIssue);
                db.SaveChanges();

                return Json(new { success = true, message = "Book issued successfully!" });
            }
            else
            {
                return Json(new { success = false, message = "The student or book not found." });
            }
        }


        public ActionResult BookIssueMembers()
        {
            var bookIssues = db.BookIssues
                .OrderByDescending(b => b.CreateDate)
                .ToList();

            var bookIssueMemberViewModels = bookIssues.Select(bookIssue => new BookIssueMemberViewModel
            {
                Name = bookIssue.Name,
                Class = bookIssue.Class,
                Section = bookIssue.Section,
                RollNo = bookIssue.RollNo,
                BookName = db.LibraryBooks.FirstOrDefault(b => b.BookId == bookIssue.Book_Id)?.Name,
                Issue_Date = bookIssue.Issue_Date,
                Due_Date = bookIssue.Due_Date,
                Is_Returned = bookIssue.Is_Returned,
                CreateDate = bookIssue.CreateDate
            }).ToList();

            return View(bookIssueMemberViewModels);
        }


        public ActionResult FineRecieving(string className, string searchTerm, int page = 1)
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId",
                "ClassName"
            );

            string defaultImagePath = Url.Content("~/Content/assets/img/passport.png");

            ViewBag.StudentPhoto = defaultImagePath;

            List<IssuedBookDTO> issuedBooks = new List<IssuedBookDTO>();

            if (!string.IsNullOrEmpty(className) && !string.IsNullOrEmpty(searchTerm))
            {

                var studentDetails = db.StuAdmissions
                    .Where(s => s.Class == className.ToString() &&
                                (s.roll_no.Contains(searchTerm) ||
                                 s.mobileno.Contains(searchTerm) ||
                                 s.Name.Contains(searchTerm)))
                    .FirstOrDefault();
                ViewBag.ClassName = className;
                ViewBag.SearchTerm = searchTerm;


                if (studentDetails != null)
                {

                    ViewBag.StudentName = studentDetails.Name;
                    ViewBag.StudentClass = studentDetails.Class;
                    ViewBag.StudentSection = studentDetails.section;
                    ViewBag.StudentAddress = studentDetails.CAdd;
                    ViewBag.StudentPhone = studentDetails.mobileno;
                    ViewBag.StudentId = studentDetails.roll_no;


                    issuedBooks = db.BookIssues
                                    .Where(b => b.RollNo == studentDetails.roll_no)
                                    .Join(db.LibraryBooks,
                                          bookIssue => bookIssue.Book_Id,
                                          LibraryBooks => LibraryBooks.BookId,
                                          (bookIssue, LibraryBooks) => new IssuedBookDTO
                                          {
                                              BookName = LibraryBooks.Name,
                                              Issue_Date = bookIssue.Issue_Date,
                                              Due_Date = bookIssue.Due_Date,
                                              Return_Date = bookIssue.Return_Date
                                          })
                                    .OrderByDescending(b => b.Issue_Date)
                                    .ToList();

                    string studentImage = string.IsNullOrEmpty(studentDetails.StudentPhoto)
                           ? defaultImagePath
                           : "../" + studentDetails.StudentPhoto;
                    ViewBag.StudentPhoto = studentImage;

                    int pageSize = 5;
                    int totalItems = issuedBooks.Count;
                    int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                    var pagedBooks = issuedBooks.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = totalPages;
                    ViewBag.PagedBooks = pagedBooks;
                }
                else
                {
                    ViewBag.ErrorMessage = "No student found matching the search criteria.";
                }
            }
            else
            {
                ViewBag.PagedBooks = new List<IssuedBookDTO>();
            }

            return View();

        }
        public ActionResult SingleReturn(string className, string searchTerm, int page = 1)
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId",
                "ClassName"
            );

            string defaultImagePath = Url.Content("~/Content/assets/img/passport.png");
            ViewBag.StudentPhoto = defaultImagePath;

            List<IssuedBookDTO> issuedBooks = new List<IssuedBookDTO>();
            ViewBag.PagedBooks = issuedBooks;

            if (!string.IsNullOrEmpty(className) && !string.IsNullOrEmpty(searchTerm))
            {
                var studentDetails = db.StuAdmissions
                    .Where(s => s.Class == className &&
                                (s.roll_no.Contains(searchTerm) ||
                                 s.mobileno.Contains(searchTerm) ||
                                 s.Name.Contains(searchTerm)))
                    .FirstOrDefault();

                ViewBag.ClassName = className;
                ViewBag.SearchTerm = searchTerm;

                if (studentDetails != null)
                {
                    ViewBag.StudentName = studentDetails.Name;
                    ViewBag.StudentClass = studentDetails.Class;
                    ViewBag.StudentSection = studentDetails.section;
                    ViewBag.StudentAddress = studentDetails.CAdd;
                    ViewBag.StudentPhone = studentDetails.mobileno;
                    ViewBag.StudentId = studentDetails.roll_no;

                    issuedBooks = db.BookIssues
                        .Where(b => b.RollNo == studentDetails.roll_no && b.Is_Returned == false)
                        .Join(db.LibraryBooks,
                              bookIssue => bookIssue.Book_Id,
                              LibraryBooks => LibraryBooks.BookId,
                              (bookIssue, LibraryBooks) => new IssuedBookDTO
                              {
                                  BookName = LibraryBooks.Name,
                                  Issue_Date = bookIssue.Issue_Date,
                                  Due_Date = bookIssue.Due_Date,
                                  Return_Date = bookIssue.Return_Date,
                                  BookId = LibraryBooks.BookId
                              })
                        .OrderByDescending(b => b.Issue_Date)
                        .ToList();

                    string studentImage = string.IsNullOrEmpty(studentDetails.StudentPhoto)
                        ? defaultImagePath
                        : "../" + studentDetails.StudentPhoto;
                    ViewBag.StudentPhoto = studentImage;

                    int pageSize = 5;
                    int totalItems = issuedBooks.Count;
                    int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                    var pagedBooks = issuedBooks.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = totalPages;
                    ViewBag.PagedBooks = pagedBooks;
                }
                else
                {
                    ViewBag.ErrorMessage = "We couldn’t find a student with that name or roll number in this class.";
                }
            }

            return View();
        }
        public ActionResult BookSearch(string searchTerm, string className)
        {
            if (string.IsNullOrEmpty(searchTerm) || string.IsNullOrEmpty(className))
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            var student = db.StuAdmissions
                .Where(s => s.Class == className &&
                            (s.roll_no.Contains(searchTerm) ||
                             s.Name.Contains(searchTerm)))
                .FirstOrDefault();

            if (student != null)
            {
                var books = db.BookIssues
                    .Where(b => b.RollNo == student.roll_no && b.Is_Returned == false)
                    .Join(db.LibraryBooks,
                        bookIssue => bookIssue.Book_Id,
                        LibraryBooks => LibraryBooks.BookId,
                        (bookIssue, LibraryBooks) => new
                        {
                            BookName = LibraryBooks.Name,
                            IssueDate = bookIssue.Issue_Date,
                            DueDate = bookIssue.Due_Date,
                            BookId = bookIssue.Book_Id
                        })
                    .ToList();

                var formattedBooks = books.Select(book => new
                {
                    book.BookName,
                    IssueDate = book.IssueDate.HasValue ? book.IssueDate.Value.ToString("yyyy-MM-dd") : "Not Available",
                    DueDate = book.DueDate.HasValue ? book.DueDate.Value.ToString("yyyy-MM-dd") : "Not Available",
                    book.BookId
                }).ToList();

                return Json(formattedBooks, JsonRequestBehavior.AllowGet);
            }

            return Json(new List<object>(), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ReissueBook(int bookId, string rollNo, string newIssueDate, string newDueDate)
        {
            var bookIssue = db.BookIssues
                .FirstOrDefault(b => b.Book_Id == bookId && b.RollNo == rollNo && b.Is_Returned == false);

            if (bookIssue != null)
            {
                bookIssue.Issue_Date = DateTime.Parse(newIssueDate);
                bookIssue.Due_Date = DateTime.Parse(newDueDate);
                bookIssue.ModDate = DateTime.Now;
                bookIssue.is_Reissued = true;

                db.SaveChanges();

                return Json(new { success = true, message = "Book reissued successfully!" });
            }

            return Json(new { success = false, message = "Book issue record not found." });
        }

        [HttpPost]
        public JsonResult BookReturn(int bookId, string rollNo, DateTime returnedDate)
        {
            var bookIssue = db.BookIssues
                .FirstOrDefault(b => b.Book_Id == bookId && b.RollNo == rollNo && b.Is_Returned == false);

            if (bookIssue != null)
            {
                bookIssue.Is_Returned = true;
                bookIssue.Return_Date = returnedDate;
                bookIssue.ModDate = DateTime.Now;

                var bookInLibrary = db.LibraryBooks.FirstOrDefault(b => b.BookId == bookIssue.Book_Id);

                if (bookInLibrary != null)
                {
                    int currentQuantity = int.TryParse(bookInLibrary.quantity, out int qty) ? qty : 0;
                    currentQuantity++;
                    bookInLibrary.quantity = currentQuantity.ToString();

                    if (currentQuantity == 1)
                    {
                        bookInLibrary.Status = "Available";
                    }

                    bookInLibrary.ModDate = DateTime.Now;
                    db.SaveChanges();

                    return Json(new { success = true, message = "Book returned successfully!" });
                }

                return Json(new { success = false, message = "Book not found in the library." });
            }

            return Json(new { success = false, message = "Book issue record not found." });
        }

        public ActionResult BulkBookIssue()
        {
            ViewBag.ClassList = new SelectList(
           db.AddClasses.Where(c => c.IsDeleted == false),
              "ClassId",
              "ClassName"
           );
            ViewBag.SectionList = new SelectList(Enumerable.Empty<SelectListItem>());
            return View();
        }

        public JsonResult GetStudentsByClassAndSection(string className, string sectionName)
        {
            var students = db.StuAdmissions
                .Where(s => s.Class == className && s.section == sectionName)
                .Select(s => new
                {
                    s.Name,
                    s.roll_no
                }).ToList();

            return Json(students);
        }

        public JsonResult GetBookDetailsById(string bookId)
        {
            var book = db.LibraryBooks.FirstOrDefault(b => b.BookId.ToString() == bookId);
            if (book != null)
            {
                return Json(new
                {
                    BookName = book.Name,
                    BookType = book.Type
                });
            }
            return Json(null);
        }

        [HttpPost]
        public JsonResult GetBookIdAndQuantity(string bookName)
        {
            var book = db.LibraryBooks.FirstOrDefault(b => b.Name == bookName);

            if (book == null)
            {
                return Json(new { error = "No matching Book ID found." });
            }

            var result = new
            {
                BookId = book.BookId.ToString(),
                Quantity = book.quantity.ToString()

            };

            return Json(result);
        }

        public JsonResult CheckBookQuantity(int bookId)
        {
            var book = db.LibraryBooks.FirstOrDefault(b => b.BookId == bookId);
            if (book != null)
            {
                return Json(new { availableQuantity = book.quantity });
            }
            return Json(new { availableQuantity = 0 });
        }

        [HttpPost]
        public JsonResult BulkIssue(List<StudentBookIssue> students, string className, string sectionName)
        {
            try
            {
                var bookQuantities = new Dictionary<int, int>();

                foreach (var student in students)
                {
                    var book = db.LibraryBooks.FirstOrDefault(b => b.BookId == student.BookId);
                    if (book != null)
                    {
                        int availableQuantity = int.Parse(book.quantity);

                        if (book.Status != "Available" || !book.Issuable)
                        {
                            return Json(new { success = false, error = $"{book.Name} is not issuable." });
                        }

                        if (book.Status == "Out of Stock")
                        {
                            return Json(new { success = false, error = $"{book.Name} is out of stock." });
                        }

                        if (!bookQuantities.ContainsKey(student.BookId))
                        {
                            bookQuantities[student.BookId] = 0;
                        }
                        bookQuantities[student.BookId]++;

                        if (bookQuantities[student.BookId] > availableQuantity)
                        {
                            return Json(new { success = false, error = $"Not enough quantity available for {book.Name}." });
                        }
                    }
                    else
                    {
                        return Json(new { success = false, error = "Invalid Book ID provided." });
                    }
                }

                // Proceed with issuing books if quantities are sufficient
                foreach (var student in students)
                {
                    var bookIssue = new BookIssue
                    {
                        Class = className,
                        Section = sectionName,
                        Name = student.Name,
                        RollNo = student.RollNo,
                        Book_Id = student.BookId,
                        Issue_Date = DateTime.Now,
                        Due_Date = DateTime.Now.AddDays(7),
                        CreateDate = DateTime.Now,
                        is_Reissued = false,
                        Is_Returned = false
                    };

                    db.BookIssues.Add(bookIssue);
                    db.SaveChanges();

                    // Update the book quantity in the Library table
                    var book = db.LibraryBooks.FirstOrDefault(b => b.BookId == student.BookId);
                    if (book != null)
                    {
                        int quantity = int.Parse(book.quantity);
                        quantity--; // Decrease the quantity

                        book.quantity = quantity.ToString();

                        // If the quantity is 0 after issuing, set the status to "Out of Stock"
                        if (quantity == 0)
                        {
                            book.Status = "Out of Stock";
                        }

                        // If the quantity is greater than or equal to 2, no change in status
                        db.SaveChanges();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        public ActionResult RapidReturn()
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId", "ClassName"
            );
            return View();
        }

        public JsonResult GetStudentsByClassAndSectionForReturn(string className, string sectionName)
        {
            var students = db.BookIssues
                .Where(b => b.Class == className && b.Section == sectionName && b.Is_Returned == false)
                .Select(b => new
                {
                    b.Name,
                    b.RollNo,
                    Book = db.LibraryBooks.Where(lib => lib.BookId == b.Book_Id).Select(lib => lib.Name).FirstOrDefault(),
                    b.Book_Id,
                    b.Issue_Date,
                    b.Due_Date
                }).ToList();

            return Json(students);
        }

        [HttpPost]
        public JsonResult BulkReturn(List<StudentBookReturn> studentBookReturns)
        {
            if (studentBookReturns == null || studentBookReturns.Count == 0)
            {
                return Json(new { success = false, message = "No students selected for return." });
            }

            foreach (var studentReturn in studentBookReturns)
            {
                var bookIssue = db.BookIssues
                                  .FirstOrDefault(b => b.Book_Id == studentReturn.BookId
                                                  && b.Name == studentReturn.Name
                                                  && b.Is_Returned == false);

                if (bookIssue != null)
                {
                    bookIssue.Is_Returned = true;
                    bookIssue.Return_Date = studentReturn.Return_Date;
                    bookIssue.ModDate = DateTime.Now;
                    db.SaveChanges();

                    var libraryBook = db.LibraryBooks.FirstOrDefault(lib => lib.BookId == studentReturn.BookId);
                    if (libraryBook != null)
                    {
                        int currentQuantity = int.TryParse(libraryBook.quantity, out int qty) ? qty : 0;

                        libraryBook.quantity = (currentQuantity + 1).ToString();

                        if (currentQuantity == 0)
                        {
                            libraryBook.Status = "Available";
                        }

                        db.SaveChanges();
                    }
                }
            }

            return Json(new { success = true, message = "Books returned successfully!" });
        }

    }
}