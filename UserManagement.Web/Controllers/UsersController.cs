using System.Linq;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Users;

namespace UserManagement.WebMS.Controllers;

[Route("users")]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public ViewResult List()
    {
        var items = _userService.GetAll().Select(p => new UserListItemViewModel
        {
            Id = p.Id,
            Forename = p.Forename,
            Surname = p.Surname,
            Email = p.Email,
            IsActive = p.IsActive,
            DateOfBirth = p.DateOfBirth
        });

        var model = new UserListViewModel
        {
            Items = items.ToList()
        };

        return View(model);
    }

    [HttpGet("filter")]
    public ViewResult FilterUsers(string filter)
    {
        IEnumerable<User> filteredUsers;

        if (filter == "activeOnly")
        {
            filteredUsers = _userService.FilterByActive(true);
        }
        else
        {
            filteredUsers = _userService.FilterByActive(false);
        }

        var users = filteredUsers.Select(p => new UserListItemViewModel
        {
            Id = p.Id,
            Forename = p.Forename,
            Surname = p.Surname,
            Email = p.Email,
            IsActive = p.IsActive,
            DateOfBirth = p.DateOfBirth
        });

        var usersModel = new UserListViewModel
        {
           Items = users.ToList()
        };

        return View("List", usersModel);
    }

    [HttpPost("addUser")]
    public IActionResult AddNewUser(UserListItemViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User
            {
                Forename = model.Forename?.ToString() ?? string.Empty,
                Surname = model.Surname?.ToString() ?? string.Empty,
                Email = model.Email?.ToString() ?? string.Empty,
                IsActive = model.IsActive,
                DateOfBirth = model.DateOfBirth
            };

            _userService.Create(user);

            return RedirectToAction("List");
        }

        return View("List", new UserListViewModel
        {
            Items = _userService.GetAll().Select(p => new UserListItemViewModel
            {
                Id = p.Id,
                Forename = p.Forename,
                Surname = p.Surname,
                Email = p.Email,
                IsActive = p.IsActive,
                DateOfBirth = p.DateOfBirth
            }).ToList()
        });
    }

    [HttpPost("deleteUser")]
    public IActionResult DeleteUser(long id)
    {
        var user = _userService.GetAll().FirstOrDefault(u => u.Id == id);

        if (user != null)
        {
            _userService.Delete(user);
        }

        return RedirectToAction("List");
    }

    [HttpPost("editUser")]
    public IActionResult EditUser(UserListItemViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = _userService.GetAll().FirstOrDefault(u => u.Id == model.Id);

            if (user != null)
            {
                user.Forename = model.Forename?.ToString() ?? string.Empty;
                user.Surname = model.Surname?.ToString() ?? string.Empty;
                user.Email = model.Email?.ToString() ?? string.Empty;
                user.DateOfBirth = model.DateOfBirth;
                user.IsActive = model.IsActive;

                _userService.Update(user);
            }
            return RedirectToAction("List");
        }

        return RedirectToAction("List");
    }
}
