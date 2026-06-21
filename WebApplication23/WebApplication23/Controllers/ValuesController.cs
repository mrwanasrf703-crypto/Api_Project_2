using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication23.Models;

namespace WebApplication23.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        private readonly HospitalManagementSystemContext _context;

        public ValuesController(HospitalManagementSystemContext context)
        {
            _context = context;
        }

        #region login
        [HttpPost("login")]
        public async Task<ActionResult> Login(string name, string password)
        {
            var userlog = await _context.Logins.FirstOrDefaultAsync(u => u.LoginUsername == name && u.UserPassword == password);

            try
            {
                if(userlog == null)
                {
                    return Unauthorized("Invalid username or password.");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(userlog);
        }
        #endregion


        #region Role
        [HttpGet]
        public IActionResult GetValues()
        {
            var values = _context.Roles.ToList();
            return Ok(values);
        }

        [HttpPost]
        public async Task<ActionResult> AddRole(string roleName, string roleDesc)
        {
            var role = new Role
            {
                RoleName = roleName,
                RoleDesc = roleDesc
            };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return Ok(role);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateRole(int roleId, string roleName, string roleDesc)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null)
            {
                return NotFound();
            }
            role.RoleName = roleName;
            role.RoleDesc = roleDesc;
            await _context.SaveChangesAsync();
            return Ok(role);
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteRole(int roleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null)
            {
                return NotFound();
            }
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion


        #region User
        [HttpGet ("user")]
        public IActionResult Getuser()
        {
            var values = _context.Users.ToList();
            return Ok(values);
        }
        [HttpPost("user")]
        public async Task<ActionResult> AddUser(string userName, string userEmail, string usermobile, string userAddress , string userRole)
        {
            var user = new User
            {
                UserName = userName,
                UserEmail = userEmail,
                UserMobile = usermobile,
                UserAddress = userAddress,
                RoleId = int.Parse(userRole)
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        [HttpPut("user")]
        public async Task<ActionResult> UpdateUser(int userId, string userName, string userEmail , string usermobile , string userAddress , string userRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            user.UserName = userName;
            user.UserEmail = userEmail;
            user.UserMobile = usermobile;
            user.UserAddress = userAddress;
            user.RoleId = int.Parse(userRole);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        [HttpDelete("user")]
        public async Task<ActionResult> DeleteUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion


        #region Doctor
        [HttpGet("doctor")]
        public IActionResult GetDoctor()
        {
            var values = _context.Doctors.ToList();
            return Ok(values);
        }

        [HttpPost("doctor")]
        public async Task<ActionResult> AddDoctor(string doctorName, string doctorEmail, string doctorMobile, string doctorpass, string doctoradd)
        {
            var doctor = new Doctor
            {
                DocName = doctorName,
                DocEmail = doctorEmail,
                DocMobile = doctorMobile,
                DocPass = doctorpass,
                DocAdd = doctoradd
            };
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return Ok(doctor);
        }

        [HttpPut("doctor")]
        public async Task<ActionResult> UpdateDoctor(int doctorId, string doctorName, string doctorEmail, string doctorMobile, string doctorpass, string doctoradd)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null)
            {
                return NotFound();
            }
            doctor.DocName = doctorName;
            doctor.DocEmail = doctorEmail;
            doctor.DocMobile = doctorMobile;
            doctor.DocPass = doctorpass;
            doctor.DocAdd = doctoradd;
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
            return Ok(doctor);
        }

        [HttpDelete("doctor")]
        public async Task<ActionResult> DeleteDoctor(int doctorId)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null)
            {
                return NotFound();
            }
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion


        #region Hospital
        [HttpGet("hospital")]
        public IActionResult GetHospital()
        {
            var values = _context.Hospitals.ToList();
            return Ok(values);
        }
        [HttpPost("hospital")]
        public async Task<ActionResult> AddHospital(string hospitaltype , string hospitaldesc, string hospitaldocid, string hospitalplace)
        {
            var hospital = new Hospital
            {
                HosType = hospitaltype,
                HosDesc = hospitaldesc,
                HosDocId = int.Parse(hospitaldocid),
                HosPlace = hospitalplace

            };
            _context.Hospitals.Add(hospital);
            await _context.SaveChangesAsync();
            return Ok(hospital);
        }
        [HttpPut("hospital")]
        public async Task<ActionResult> UpdateHospital(int hospitalId, string hospitaltype, string hospitaldesc, string hospitaldocid, string hospitalplace)
        {
            var hospital = await _context.Hospitals.FindAsync(hospitalId);
            if (hospital == null)
            {
                return NotFound();
            }
            hospital.HosType = hospitaltype;
            hospital.HosDesc = hospitaldesc;
            hospital.HosDocId = int.Parse(hospitaldocid);
            hospital.HosPlace = hospitalplace;
            _context.Hospitals.Update(hospital);
            await _context.SaveChangesAsync();
            return Ok(hospital);
        }
        [HttpDelete("hospital")]
        public async Task<ActionResult> DeleteHospital(int hospitalId)
        {
            var hospital = await _context.Hospitals.FindAsync(hospitalId);
            if (hospital == null)
            {
                return NotFound();
            }
            _context.Hospitals.Remove(hospital);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion


        #region Patient
        [HttpGet("patient")]
        public IActionResult GetPatient()
        {
            var values = _context.Patients.ToList();
            return Ok(values);
        }

        [HttpPost("patient")]
        public async Task<ActionResult> AddPatient(string patientname, string patientemail, string patientmobile, string patientaddress , int id)
        {
            var patient = new Patient
            {
                PatName = patientname,
                PatEmail = patientemail,
                PatMobile = patientmobile,
                PatAdd = patientaddress,
                HosId = id
            };
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return Ok(patient);
        }

        [HttpPut("patient")]
        public async Task<ActionResult> UpdatePatient(int patientId, string patientname, string patientemail, string patientmobile, string patientaddress , int id)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }
            patient.PatName = patientname;
            patient.PatEmail = patientemail;
            patient.PatMobile = patientmobile;
            patient.PatAdd = patientaddress;
            patient.HosId = id;
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
            return Ok(patient);
        }

        [HttpDelete("patient")]
        public async Task<ActionResult> DeletePatient(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion
    }
}

