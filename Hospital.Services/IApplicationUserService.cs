using Hospital.Utilities;
using Hospital.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services
{
    public interface IApplicationUserService
    {
        PagedResults<ApplicationUserViewModel> GetAll(int PageNumber, int PageSize);
        PagedResults<ApplicationUserViewModel> GetAllDoctor(int PageNumber, int PageSize);
        PagedResults<ApplicationUserViewModel> GetAllPatient(int PageNumber, int PageSize);
        PagedResults<ApplicationUserViewModel> SearchDoctor(int PageNumber, int PageSize,string speciality = null);

    }
}
