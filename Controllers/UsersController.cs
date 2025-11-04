using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolicyManagement.Data;
using PolicyManagement.Models;
using System.Security.Claims;

namespace PolicyManagement.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _dbcontext;

        public UsersController(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost]
        [Route("register")]

        public IActionResult Register(UserRegister register)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var companyId = User.FindFirstValue("CompanyId");

            var newuser = new UserNew
            {
                FullName = register.FullName,
                Email = register.Email,
                Phone = register.Phone,
                CompanyId = Convert.ToInt32(companyId),
                Password = register.Password,
                RoleId = register.RoleId,
                ManagerId = register.ManagerId
            };
            _dbcontext.UserNews.Add(newuser);
            _dbcontext.SaveChanges();
            var leavebalance = new LeaveBalance()
            {
                UserId = newuser.UserId,
                TotalLeaves = 20,
                UsedLeaves = 0,
                LastLeaves = 20
            };
            _dbcontext.LeaveBalances.Add(leavebalance);
            _dbcontext.SaveChanges();
            return Ok("User registered successfully");
        }

        [HttpPut]
        [Route("{UserId}")]

        public IActionResult UpdateUser(int UserId, UpdateUser update)
        {
            var getuserid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userrole = _dbcontext.UserNews.FirstOrDefault(u => u.UserId == getuserid);
            var user = _dbcontext.UserNews.FirstOrDefault(u => u.UserId == UserId);

            if (user == null)
            {
                return NotFound("User not found");
            }
            if (userrole != null && userrole.RoleId == 2 && user.ManagerId != getuserid)
            {
                return Forbid("You are not authorized to update this user");
            }
            if (!string.IsNullOrEmpty(update.Phone))
            {
                user.Phone = update.Phone;
            }
            if (!string.IsNullOrEmpty(update.Password))
            {
                user.Password = update.Password;
            }
            _dbcontext.UserNews.Update(user);
            _dbcontext.SaveChanges();
            return Ok("User updated successfully");

        }
        [HttpGet]
        [Route("teammembers")]

        public IActionResult TeamMembers()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var getmanagerid = _dbcontext.UserNews.FirstOrDefault(u => u.UserId == userid);
            if (getmanagerid == null)
            {
                return NotFound("Manager not found");
            }
            var teammembers = _dbcontext.UserNews.Where(u => u.ManagerId == getmanagerid.ManagerId || u.ManagerId == userid).ToList();
            List<MemberResponse> response = new();
            foreach (var member in teammembers)
            {
                int managerid = 1;
                if (member.ManagerId == null)
                {
                    managerid = -1;
                }
                response.Add(new MemberResponse
                {
                    UserId = member.UserId,
                    FullName = member.FullName,
                    Email = member.Email,
                    Phone = member.Phone,
                    RoleId = (int)member.RoleId,
                    ManagerId = (int)member.ManagerId
                });
            }
            return Ok(response);
        }
        [HttpGet]
        [Route("attendancelog")]
        public IActionResult AttendanceLog(int? UserId, DateOnly? FromDate, DateOnly? ToDate, DateOnly? date)
        {

            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            IQueryable<AttendanceLog> attendance = _dbcontext.AttendanceLogs.Where(u => u.UserId == userid);

            if (UserId.HasValue)
            {
                attendance = _dbcontext.AttendanceLogs.Where(u => u.UserId == UserId);
            }
            if (FromDate.HasValue && ToDate.HasValue)
            {
                attendance = attendance.Where(a => a.Date >= FromDate.Value && a.Date <= ToDate.Value);
            }
            else if (date.HasValue)
            {
                attendance = attendance.Where(a => a.Date == date);
            }
            if (attendance == null)
            {
                return NotFound("No attendance found");
            }
            return Ok(attendance.ToList());

        }



        [HttpPost]
        [Route("leaves")]

        public IActionResult RequestLeaves(LeaveRequest request)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var managerid = _dbcontext.UserNews.FirstOrDefault(u => u.UserId == Convert.ToInt32(userid));
            var newleave = new Leaf()
            {
                UserId = Convert.ToInt32(userid),
                ManagerId = (int)managerid.ManagerId,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Reason = request.Reason,
                LeaveStatus = "Pending"
            };
            _dbcontext.Leaves.Add(newleave);
            _dbcontext.SaveChanges();

            var getleavebalance = _dbcontext.LeaveBalances.FirstOrDefault(u => u.UserId == Convert.ToInt32(userid));
            if (getleavebalance != null)
            {
                int getleaves = newleave.ToDate.DayNumber - newleave.FromDate.DayNumber;
                getleavebalance.UsedLeaves += getleaves;
                getleavebalance.LastLeaves -= getleaves;

            }
            else
            {
                return BadRequest();
            }
            _dbcontext.LeaveBalances.Update(getleavebalance);
            _dbcontext.SaveChanges();
            return Ok("Leaves requested succesfully");

        }

        [HttpPost]
        [Route("leaves/cancel/{leaveId}")]
        public IActionResult CancelLeave(int leaveId)
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var leave = _dbcontext.Leaves.FirstOrDefault(l => l.LeaveId == leaveId && l.UserId == userid);
            if (leave == null)
            {
                return NotFound("Leave request not found");
            }
            _dbcontext.Remove(leave);
            _dbcontext.SaveChanges();
            var getleavebalance = _dbcontext.LeaveBalances.FirstOrDefault(u => u.UserId == userid);
            if (getleavebalance == null)
            {
                return NotFound("Leave balance not found");
            }
            getleavebalance.LastLeaves += (leave.ToDate.DayNumber - leave.FromDate.DayNumber);
            getleavebalance.UsedLeaves -= (leave.ToDate.DayNumber - leave.FromDate.DayNumber);

            _dbcontext.LeaveBalances.Update(getleavebalance);
            _dbcontext.SaveChanges();
            return Ok("Leave cancelled successfully");
        }
        [HttpGet]
        [Route("leaves")]
        public IActionResult MyLeaves()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var getleaves = _dbcontext.Leaves.Where(u => u.UserId == userid).ToList();
            if (getleaves == null)
            {
                return NotFound("No leaves found");
            }
            return Ok(getleaves);

        }
        [HttpGet]
        [Route("leaves/requested")]
        public IActionResult RequestedToMe()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var getleaves = _dbcontext.Leaves.Where(u => u.ManagerId == userid && u.LeaveStatus == "Pending").ToList();
            if (getleaves == null)
            {
                return NotFound("No leaves found");
            }
            return Ok(getleaves);

        }

        [HttpPost]
        [Route("leaves/{leaveId}/approve")]

        public IActionResult ApproveLeave(int leaveId)
        {
            var leave = _dbcontext.Leaves.FirstOrDefault(l => l.LeaveId == leaveId);
            if (leave == null)
            {
                return NotFound("Leave request not found");
            }
            leave.LeaveStatus = "Approved";
            _dbcontext.Leaves.Update(leave);
            _dbcontext.SaveChanges();
            return Ok("Leave approved successfully");


        }
        [HttpPost]
        [Route("leaves/{leaveId}/reject")]

        public IActionResult RejectLeave(int leaveId)
        {
            var leave = _dbcontext.Leaves.FirstOrDefault(l => l.LeaveId == leaveId);
            if (leave == null)
            {
                return NotFound("Leave request not found");
            }
            leave.LeaveStatus = "Rejected";
            _dbcontext.Leaves.Update(leave);
            _dbcontext.SaveChanges();

            var getleavebalance = _dbcontext.LeaveBalances.FirstOrDefault(u => u.UserId == leave.UserId);
            if (getleavebalance == null)
            {
                return NotFound("Leave balance not found");
            }
            getleavebalance.LastLeaves += (leave.ToDate.DayNumber - leave.FromDate.DayNumber);
            getleavebalance.UsedLeaves -= (leave.ToDate.DayNumber - leave.FromDate.DayNumber);
            return Ok("Leave rejected successfully");


        }
        [HttpPost]
        [Route("clockin")]
        public IActionResult ClockIn()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var getattendance = _dbcontext.AttendanceLogs.FirstOrDefault(u => u.UserId == userid && u.Date == DateOnly.FromDateTime(DateTime.Now) && u.UserId == userid);
            if (getattendance != null)
            {
                return Ok("Clocked In already");
            }
            var attendance = new AttendanceLog()
            {
                UserId = userid,
                ClockInTime = TimeOnly.FromDateTime(DateTime.Now),
                ClockOutTime = null,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Status = "Present"


            };
            _dbcontext.AttendanceLogs.Add(attendance);
            _dbcontext.SaveChanges();
            return Ok("Clocked in successfully");
        }

        [HttpPost]
        [Route("clockout")]
        public IActionResult ClockOut()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var attendance = _dbcontext.AttendanceLogs.FirstOrDefault(a => a.UserId == userid && a.Date == DateOnly.FromDateTime(DateTime.Now));
            if (attendance == null)
            {
                return NotFound("Not Clocked In . Please clock in ");
            }
            attendance.ClockOutTime = TimeOnly.FromDateTime(DateTime.Now);
            _dbcontext.AttendanceLogs.Update(attendance);
            _dbcontext.SaveChanges();
            return Ok("Clocked out successfully");
        }

        [HttpPost]
        [Route("adjustrequest")]

        public IActionResult AdjustAttendance(AdjustRequest request)
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var managerid = _dbcontext.UserNews.FirstOrDefault(u => u.UserId == userid);
            var attendance = _dbcontext.AttendanceLogs.FirstOrDefault(a => a.UserId == userid && a.Date == request.Date);
            if (attendance == null)
            {
                var createnew = new AttendanceLog()
                {
                    UserId = userid,
                    Date = request.Date,
                    Status = "Absent"
                };
                _dbcontext.AttendanceLogs.Add(createnew);
                _dbcontext.SaveChanges();
            }
            var createadjust = new Adjustattendance()
            {
                UserId = userid,
                ManagerId = managerid.ManagerId,
                ClockInTime = request.ClockInTime,
                ClockOutTime = request.ClockOutTime,
                Date = request.Date,
                AdjustStatus = "Pending"
            };
            _dbcontext.Adjustattendances.Add(createadjust);
            _dbcontext.SaveChanges();
            return Ok("Adjustment request sent successfully");

        }

        [HttpGet]
        [Route("adjustmentsrequested")]

        public IActionResult AdjustmentsRequested()
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var getadjustments = _dbcontext.Adjustattendances.Where(u => u.ManagerId == userid && u.AdjustStatus == "Pending").ToList();
            if (getadjustments == null)
            {
                return NotFound("No adjustment requests found");
            }
            return Ok(getadjustments);
        }

        [HttpPost]
        [Route("adjustments/{adjustId}/approve")]
        public IActionResult ApproveRequest(int adjustId)
        {
            var adjustment = _dbcontext.Adjustattendances.FirstOrDefault(a => a.AdjustId == adjustId);
            if (adjustment == null)
            {
                return NotFound("Adjustment request not found");
            }
            adjustment.AdjustStatus = "Approved";
            _dbcontext.Adjustattendances.Update(adjustment);
            var attendance = _dbcontext.AttendanceLogs.FirstOrDefault(a => a.UserId == adjustment.UserId && a.Date == adjustment.Date);
            if (attendance != null)
            {
                attendance.ClockInTime = adjustment.ClockInTime;
                attendance.ClockOutTime = adjustment.ClockOutTime;
                attendance.Status = "Present";
                _dbcontext.AttendanceLogs.Update(attendance);
            }
            _dbcontext.SaveChanges();
            return Ok("Adjustment request approved successfully");
        }

        [HttpPost]
        [Route("permissions")]

        public IActionResult AddPermissions(List<PermRequest> request)
        {
            var userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            List<Permission> permissions = new();
            foreach(var requestitem in request)
            {
                var newpermission = new Permission()
                {
                    UserId = requestitem.UserId,
                    ActionMethod = requestitem.ActionMethod,
                    Resource = requestitem.Resource
                };
                permissions.Add(newpermission);
              
            }
            
            _dbcontext.Permissions.AddRange(permissions);
            _dbcontext.SaveChanges();
            return Ok("Permission added successfully");
        }
    }
}