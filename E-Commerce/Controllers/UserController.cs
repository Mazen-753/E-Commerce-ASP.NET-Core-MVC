using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Models;
using Models.ViewModel;
using NuGet.Packaging.Signing;
using Utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IOrderRepository orderRepository;

        public UserController(UserManager<ApplicationUser> userManager
            ,RoleManager<IdentityRole> roleManager
            ,IOrderRepository orderRepository)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.orderRepository = orderRepository;
        }


        public async Task<IActionResult> Index()
        {
            var users = await userManager.Users.ToListAsync();
            var userList = new List<ApplicationUserVM>();

            foreach(var item in users)
            {
                var roles = await userManager.GetRolesAsync(item);
                userList.Add(new ApplicationUserVM
                {
                    UserId = item.Id,
                    UserName = item.UserName,
                    FullName = item.FullName,
                    Email = item.Email,
                    Roles = roles,
                }); 
            }
            return View(userList);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var roles = await roleManager.Roles
                .Select(r => new RoleVM { RoleName = r.Name, IsSelected = false })
                .ToListAsync();

            var AddUserviewModel = new AddUserViewModel
            {
                Roles = roles
            };

            return View("Add", AddUserviewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddUserViewModel userViewModel)
        {
            if (ModelState.IsValid)
            {
                var selectedRules = userViewModel.Roles
                    .Where(r => r.IsSelected)
                    .Select(r => r.RoleName).ToList();

                if (!selectedRules.Any())
                {
                    ModelState.AddModelError("", "At Least One rule must be selected.");
                    return View(userViewModel);
                }
                var user = new ApplicationUser
                {
                    UserName = userViewModel.UserName,
                    Email = userViewModel.Email,
                    FullName = userViewModel.FullName,
                    Address = userViewModel.Address
                };
                var result = await userManager.CreateAsync(user, userViewModel.Password);

                if (result.Succeeded)
                {
                    var roleResult = await userManager.AddToRolesAsync(user, selectedRules);
                    if (!roleResult.Succeeded)
                    {
                        foreach(var error in roleResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                    }
                    TempData["SuccessMessage"] = "User Added Successfully";
                    return RedirectToAction("Index");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            if(userViewModel.Roles == null)
            {
                userViewModel.Roles = await roleManager.Roles
                    .Select(r => new RoleVM { RoleName = r.Name, IsSelected = false })
                    .ToListAsync();
            }
            return View(userViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("NotFoundPage", "Home");

            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await roleManager.Roles.ToListAsync();
            var roleVms = new List<RoleVM>();
            foreach(var role in roles)
            {
                var isSeleced = await userManager.IsInRoleAsync(user, role.Name);
                roleVms.Add(new RoleVM
                {
                    RoleName = role.Name,
                    IsSelected = isSeleced
                });

            }
            var profileVM = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Address = user.Address,
                UserName = user.UserName,
                Roles = roleVms
            };
            return View("Edit", profileVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, ProfileViewModel profileViewModel)
        {
            if(!ModelState.IsValid) return View(profileViewModel);

            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.FullName = profileViewModel.FullName;
            user.Email = profileViewModel.Email;
            user.Address = profileViewModel.Address;
            user.UserName = profileViewModel.UserName;

            var existingRoles = await userManager.GetRolesAsync(user);
            var selectedRoles = profileViewModel.Roles.Where(r => r.IsSelected == true)
                .Select(r => r.RoleName).ToList();

            var rolesToAdd = selectedRoles.Except(existingRoles).ToList();
            var rolesToRemove = existingRoles.Except(selectedRoles).ToList();

            if (rolesToAdd.Any())
            {
                var addREsult = await userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addREsult.Succeeded)
                {
                    foreach (var error in addREsult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(profileViewModel);
                }
            }

            if (rolesToRemove.Any())
            {
                var removeRoles = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeRoles.Succeeded)
                {
                    foreach (var error in removeRoles.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(profileViewModel);
                }
            }

            var result = await userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "User has Been Modified successfully!";
                return RedirectToAction("Index");
            }

            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(profileViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var deltedModel = new DeleteUserViewModel
            {
                UserID = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName
            };
            return View(deltedModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            else
            {
                TempData["SuccessMessage"] = "User Deleted Successfully!";
                return RedirectToAction("Index");
            }

            return View("Delete", new DeleteUserViewModel { UserID = id });
        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Index", "Home");

            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return RedirectToAction("NoFoundPage", "Home");

            var roles = await roleManager.Roles.ToListAsync();
            var roleVm = new List<RoleVM>();
            foreach(var role in roles)
            {
                var isSelected = await userManager.IsInRoleAsync(user, role.Name);
                roleVm.Add(new RoleVM
                {
                    RoleName = role.Name,
                    IsSelected = isSelected
                });
            }

            var userViewModel = new UserRoleVm
            {
                UserId = userId,
                UserName = user.UserName,
                Roles = roleVm
            };
            return View(userViewModel); 
        }

        [HttpPost]
        public async Task<IActionResult> ManageRoles(UserRoleVm userRoleVm)
        {
            if (userRoleVm == null)
            {
                TempData["ErrorMessage"] = "There was an issue with the role data, please try again.";
                return RedirectToAction("ManageRoles", new { userId = userRoleVm?.UserId });
            }
            var user = await userManager.FindByIdAsync(userRoleVm.UserId);
            if (user == null) return RedirectToAction("NotFoundPage", "Home");

            var existingRoles = await userManager.GetRolesAsync(user);
            var selectedRoles = userRoleVm.Roles.FirstOrDefault(r => r.IsSelected)?.RoleName;


            if (string.IsNullOrEmpty(selectedRoles))
            {
                TempData["ErrorMessage"] = "No Role Selected, please Choose a role.";
                return RedirectToAction("ManageRoles", new {userId = userRoleVm.UserId});
            }

            await userManager.RemoveFromRolesAsync(user, existingRoles);
            await userManager.AddToRoleAsync(user, selectedRoles);

            TempData["SuccessMessage"] = "Role updated successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult AllUserOrders(string id)
        {
            var orders = orderRepository.GetAll([e => e.OrderItems, e => e.Discount
            , e => e.Payment, e => e.User],
            expression: e => e.UserId == id);
            return View(orders);
        }

    }
}
