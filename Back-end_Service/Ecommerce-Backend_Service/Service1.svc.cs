using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace IFM2B_Group_Prac_Service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        DataClasses1DataContext db = new DataClasses1DataContext();

        public bool AddMan(string Uname, string Usurname, string Uemail, string UphoneNumber, string UstreetAddress, string Usurburb, string UpostalCode, string Upassword, string UType)
        {
            var newMan = UserRegister(Uname, Usurname, Uemail, UphoneNumber, UstreetAddress, Usurburb, UpostalCode, Upassword, UType);
            if(newMan)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddProd(string brand, string category, string itemtype, string prodName, decimal price, decimal discount, string image, int stock, string description, int sold)
        {
            var newProd = new Product()
            {
                Brand = brand,
                Category = category,
                Item_Type = itemtype,
                Prod_Name = prodName,
                Price = price,
                DiscountedPrice = discount,
                Image = image,
                Stock = stock,
                Description = description,
                Sold = sold,
            };
            db.Products.InsertOnSubmit(newProd);
            try
            {
                db.SubmitChanges();
                return true;
            }
            catch (Exception e)
            {
                e.GetBaseException();
                return false;
            }
        }

        public bool ChangeAdress(int id, string StreetAddress, string Suburb, string PCode)
        {
            var editAddress = (from u in db.Users
                               where u.U_Id.Equals(id)
                               select u).FirstOrDefault();

            editAddress.StreetAddress = StreetAddress;
            editAddress.Surburb = Suburb;
            editAddress.PostalCode = PCode;

            try
            {
                db.SubmitChanges();
                return true;
            }
            catch (Exception e)
            {
                e.GetBaseException();
                return false;
            }

        }

        public bool ChangeContacts(int id, string email, string phone)
        {
            var editContact = (from u in db.Users
                               where u.U_Id.Equals(id)
                               select u).FirstOrDefault();
            editContact.Email = email;
            editContact.PhoneNumber = phone;

            try
            {
                db.SubmitChanges();
                return true;
            }
            catch (Exception e)
            {
                e.GetBaseException();
                return false;
            }
        }

        public bool ChangePassword(int id, string oldPassword, string newPassword)
        {
            var editPass = (from u in db.Users
                            where u.U_Id.Equals(id)
                            select u).FirstOrDefault();
            if(oldPassword == editPass.Password)
            {
                editPass.Password = newPassword;

                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch(Exception e)
                {
                    e.GetBaseException();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public int countActiveProducts()
        {
            dynamic prods = (from p in db.Products where p.Stock.Equals(1) select p).DefaultIfEmpty();
            List<Product> products = new List<Product>();
            int totUsers = 0;

            foreach (Product p in prods)
            {
                products.Add(p);
            }

            totUsers = products.Count;

            return totUsers;
        }

        public int countUsers()
        {
            dynamic user = (from p in db.Users select p).DefaultIfEmpty();
            List<User> userCount = new List<User>();
            int totUsers = 0;

            foreach (User u in userCount)
            {
                userCount.Add(u);
            }

            totUsers = userCount.Count;

            return totUsers;
        }

        public bool CreateFeedback(string name, string email, string phone, string message)
        {
            var feedback = new Feedback
            {
                Name = name,
                Email = email,
                Phone = phone,
                Message = message
            };

            db.Feedbacks.InsertOnSubmit(feedback);

            try
            {
                db.SubmitChanges();
                return true;
            }
            catch(Exception e)
            {
                e.GetBaseException();
                return false;
            }
        }

        public bool DeleteAccount(int id)
        {
            var theUser = (from u in db.Users
                        where u.U_Id.Equals(id)
                        select u).FirstOrDefault();
            if(theUser != null)
            {
                theUser.Active = 0;
                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch(Exception e)
                {
                    e.GetBaseException();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool DeleteProd(int ProdId)
        {
            var delProd = (from p in db.Products
                           where p.P_Id.Equals(ProdId)
                           select p).FirstOrDefault();
            delProd.Stock = 0;

            db.Products.InsertOnSubmit(delProd);
            try
            {
                db.SubmitChanges();
                return true;
            }
            catch(Exception e)
            {
                e.GetBaseException();
                return false;
            }
        }

        public bool EditProd(int prodId, string brand, string category, string itemtype, string prodName, decimal price, decimal discount, string image, int stock, string description, int sold)
        {
            var prodEdit = (from p in db.Products
                            where p.P_Id.Equals(prodId)
                            select p).FirstOrDefault();

            prodEdit.Brand = brand;
            prodEdit.Category = category;
            prodEdit.Item_Type = itemtype;
            prodEdit.Prod_Name = prodName;
            prodEdit.Price = price;
            prodEdit.DiscountedPrice = discount;
            prodEdit.Image = image;
            prodEdit.Stock = stock;
            prodEdit.Description = description;
            prodEdit.Sold = sold;

            try
            {
                db.SubmitChanges();
                return true;
            }
            catch(Exception e)
            {
                e.GetBaseException();
                return false;
            }
            
        }

        public List<Feedback> GetFeedback()
        {
            var theFeedbacks = new List<Feedback>();
            var theFeedback = (from f in db.Feedbacks
                               select f).DefaultIfEmpty();
            if(theFeedback != null)
            {
                foreach(Feedback feed in theFeedback)
                {
                    theFeedbacks.Add(feed);
                }
                return theFeedbacks;
            }
            else
            {
                return null;
            } 
                
        }

        public Invoice GetInvoice(int invID)
        {
            var theInv = (from i in db.Invoices
                           where i.I_Id.Equals(invID)
                           select i).FirstOrDefault();
            if (theInv != null)
            {
                return theInv;
            }
            else
            {
                return null;
            };
        }

        public Product GetProduct(int prodId)
        {
            var theProd = (from p in db.Products
                           where p.P_Id.Equals(prodId)
                           select p).FirstOrDefault();
            if (theProd != null)
            {
                return theProd;
            }
            else
            {
                return null;
            }
        }

        public List<Product> getProducts()
        {
            dynamic prods = (from p in db.Products where p.Stock.Equals(1) select p).DefaultIfEmpty();
            List<Product> products = new List<Product>();

            foreach (Product p in prods)
            {
                products.Add(p);
            }

            return products;
        }

        public User GetUser(int userID)
        {
            var theUser = (from u in db.Users
                            where u.U_Id.Equals(userID)
                            select u).FirstOrDefault();
            if(theUser != null)
            {
                return theUser;
            }
            else
            {
                return null;
            }
        }

        public bool isManager(int uID)
        {
            var SysUser = (from u in db.Users
                           where u.U_Id.Equals(uID)
                           select u).FirstOrDefault();

            string manager = "Manager";
            if (SysUser != null)
            {
                if (manager == SysUser.UserType)
                {
                    return true;
                }
                else 
                { 
                    return false; 
                }
            }
            else 
            { 
                return false; 
            }
        }

        public decimal CalcPointsEarned(decimal TotAmount)
        {
            return (TotAmount / 1000);
        }

        public int makeInvoice(int userID, decimal amount, DateTime date, decimal PointsEarned)
        {
            var inv = new Invoice
            {
                U_Id = userID,
                Amount = amount,
                Date_ = DateTime.Now,
                PointsEarned = CalcPointsEarned(amount)
            };
            db.Invoices.InsertOnSubmit(inv);
            try
            {
                db.SubmitChanges();
                
            }
            catch (Exception e)
            {
                e.GetBaseException();
                
            }
            return inv.I_Id;
        }

        public bool ProductExists(int prodId)
        {
            var prodInQuestion = (from p in db.Products
                                  where p.P_Id.Equals(prodId) && p.Stock > 0
                                  select p).FirstOrDefault();
            if (prodInQuestion != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int totItemsSold()
        {
            int totSold = (from i in db.Products select i.Sold).Sum();

            return totSold;
        }

        public decimal totRevenue()
        {
            decimal totRev = (from i in db.Invoices select i.Amount).Sum();

            return totRev;
        }

        public bool UserExist(string email)
        {
            var userInQuestion = (from u in db.Users
                                  where u.Email.Equals(email)
                                  select u).FirstOrDefault();
            if(userInQuestion != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int UserLogin(string Uemail, string password)
        {
            var loguser = (from u in db.Users
                           where u.Email.Equals(Uemail) && u.Password.Equals(password) && u.Active.Equals(1)
                           select u).FirstOrDefault();
            if(loguser != null)
            {
                return loguser.U_Id;
            }
            else
            {
                return 0;
            }
        }

        public bool UserRegister(string Uname, string Usurname, string Uemail, string UphoneNumber, string UstreetAddress, string Usurburb, string UpostalCode, string Upassword, string UType)
        {
            var newUser = new User
            {
                Name = Uname,
                Surname = Usurname,
                Email = Uemail,
                PhoneNumber = UphoneNumber,
                StreetAddress = UstreetAddress,
                Surburb = Usurburb,
                PostalCode = UpostalCode,
                Password = Upassword,
                UserType = UType,
                Active = 1
            };
            db.Users.InsertOnSubmit(newUser);
            try
            {
                db.SubmitChanges();
                return true;
            }
            catch(Exception e)
            {
                e.GetBaseException();
                return false;
            }
        }
    }
}
