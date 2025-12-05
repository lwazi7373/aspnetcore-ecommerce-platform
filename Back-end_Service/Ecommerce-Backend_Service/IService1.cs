using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace IFM2B_Group_Prac_Service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        List<Product> getProducts();

        [OperationContract]
        bool UserRegister(string Uname, string Usurname, string Uemail, string UphoneNumber, string UstreetAddress, string Usurburb, string UpostalCode, string Upassword, string UType);

        [OperationContract]
        bool UserExist(string email);

        [OperationContract]
        int UserLogin(string Uemail, string password);

        [OperationContract]
        bool isManager(int uID);

        [OperationContract]
        int makeInvoice(int userID, decimal amount, DateTime date, decimal loyaltyPoints);

        [OperationContract]
        User GetUser(int userID);

        [OperationContract]
        Product GetProduct(int prodId);

        [OperationContract]
        Invoice GetInvoice(int invID);

        [OperationContract]
        bool AddMan(string Uname, string Usurname, string Uemail, string UphoneNumber, string UstreetAddress, string Usurburb, string UpostalCode, string Upassword, string UType);

        [OperationContract]
        bool ProductExists(int prodId);

        [OperationContract]
        bool AddProd(string brand, string category, string itemtype, string prodName, decimal price, decimal discount, string image, int stock, string description, int sold);

        [OperationContract]
        bool EditProd(int prodId, string brand, string category, string itemtype, string prodName, decimal price, decimal discount, string image, int stock, string description, int sold);

        [OperationContract]
        bool DeleteProd(int ProdId);

        [OperationContract]
        bool ChangePassword(int id, string oldPassword, string newPassword);

        [OperationContract]
        bool ChangeAdress(int id, string StreetAddress, string Suburb, string PCode);

        [OperationContract]
        bool ChangeContacts(int id, string email, string phone);

        [OperationContract]
        bool CreateFeedback(string name, string email, string phone, string message);

        [OperationContract]
        List<Feedback> GetFeedback();

        [OperationContract]
        bool DeleteAccount(int id);

        [OperationContract]
        int countUsers();

        [OperationContract]
        int countActiveProducts();

        [OperationContract]
        decimal totRevenue();

        [OperationContract]
        int totItemsSold();

        [OperationContract]
        decimal CalcPointsEarned(decimal TotAmount);
    }
}
