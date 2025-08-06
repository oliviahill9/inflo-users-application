using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Services.Domain.Interfaces;
using UserManagement.Web.Models.Users;
using UserManagement.WebMS.Controllers;

namespace UserManagement.Data.Tests;

public class UserControllerTests
{
    [Fact]
    public void List_WhenServiceReturnsUsers_ModelMustContainUsers()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var controller = CreateController();
        var users = SetupUsers();

        // Act: Invokes the method under test with the arranged parameters.
        var result = controller.List();

        // Assert: Verifies that the action of the method under test behaves as expected.
        result.Model
            .Should().BeOfType<UserListViewModel>()
            .Which.Items.Should().BeEquivalentTo(users);
    }

    [Fact]
    public void FilterUsers_WithActiveOnly_ReturnsOnlyActiveUsers()
    {
        // Arrange: Initializes objects and sets the value of isActive to true.
        var controller = CreateController();
        var users = SetupUsers(isActive: true);

        // Act: Invokes FilterUsers with "activeOnly".
        var result = controller.FilterUsers("activeOnly");

        // Assert: Verifies that the result contains only active users.
        result.Model.Should().BeOfType<UserListViewModel>()
            .Which.Items.All(u => u.IsActive).Should().BeTrue();
    }

    [Fact]
    public void FilterUsers_WithNonActive_ReturnsOnlyNonActiveUsers()
    {
        // Arrange: Initializes objects and sets the value of isActive to false.
        var controller = CreateController();
        var users = SetupUsers(isActive: false);

        // Act: Invokes FilterUsers with "nonActive".
        var result = controller.FilterUsers("nonActive");

        // Assert: Verifies that the result contains only non-active users.
        result.Model.Should().BeOfType<UserListViewModel>()
            .Which.Items.All(u => !u.IsActive).Should().BeTrue();
    }

    [Fact]
    public void AddNewUser_WithValidModel_CreatesUserAndRedirects()
    {
        // Arrange: Initializes objects and sets the model with valid user data.
        var controller = CreateController();
        var model = new UserListItemViewModel
        {
            Forename = "Test",
            Surname = "User",
            Email = "test@example.com",
            IsActive = true,
            DateOfBirth = DateTime.Today
        };

        // Act: Invokes AddNewUser with the model.
        var result = controller.AddNewUser(model);

        // Assert: Verifies that the user service's Create method was called with the correct user data
        // and that the result is a redirect to the List action.
        _userService.Verify(s => s.Create(It.Is<User>(u =>
            u.Forename == model.Forename &&
            u.Surname == model.Surname &&
            u.Email == model.Email &&
            u.IsActive == model.IsActive &&
            u.DateOfBirth == model.DateOfBirth
        )), Times.Once);

        result.Should().BeOfType<RedirectToActionResult>()
            .Which.ActionName.Should().Be("List");
    }

    [Fact]
    public void DeleteUser_WithValidId_DeletesUserAndRedirects()
    {
        // Arrange: Initializes objects and sets up a user to be deleted.
        var controller = CreateController();
        var users = SetupUsers();
        var userId = users[0].Id;

        // Act: Invokes DeleteUser with the user ID.
        var result = controller.DeleteUser(userId);

        // Assert: Verifies that the user service's Delete method was called with the correct user ID
        _userService.Verify(s => s.Delete(It.Is<User>(u => u.Id == userId)), Times.Once);
        result.Should().BeOfType<RedirectToActionResult>()
            .Which.ActionName.Should().Be("List");
    }

    [Fact]
    public void EditUser_WithValidModel_UpdatesUserAndRedirects()
    {
        // Arrange: Initializes objects and sets the model with updated user data.
        var controller = CreateController();
        var users = SetupUsers();
        var model = new UserListItemViewModel
        {
            Id = users[0].Id,
            Forename = "Updated",
            Surname = "User",
            Email = "updated@example.com",
            IsActive = false,
            DateOfBirth = DateTime.Today.AddYears(-20)
        };

        // Act: Invokes EditUser with the model.
        var result = controller.EditUser(model);

        // Assert: Verifies that the user service's Update method was called with the correct user data
        _userService.Verify(s => s.Update(It.Is<User>(u =>
            u.Id == model.Id &&
            u.Forename == model.Forename &&
            u.Surname == model.Surname &&
            u.Email == model.Email &&
            u.IsActive == model.IsActive &&
            u.DateOfBirth == model.DateOfBirth
        )), Times.Once);

        result.Should().BeOfType<RedirectToActionResult>()
            .Which.ActionName.Should().Be("List");
    }

    private User[] SetupUsers(string forename = "Johnny", string surname = "User", string email = "juser@example.com", bool isActive = true)
    {
        var users = new[]
        {
            new User
            {
                Forename = forename,
                Surname = surname,
                Email = email,
                IsActive = isActive
            }
        };

        _userService
            .Setup(s => s.GetAll())
            .Returns(users);

        return users;
    }

    private readonly Mock<IUserService> _userService = new();
    private UsersController CreateController() => new(_userService.Object);
}
