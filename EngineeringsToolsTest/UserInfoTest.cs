using EngineeringToolsCV_1.DatabaseManager;
using EngineeringToolsCV_1.Models;
using EngineeringToolsCV_1.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace EngineeringsToolsTest
{
	[TestClass]
	public class UserInfoTest
	{
		[TestMethod]
		public async Task Login_WithCorrectCredentials_ShouldReturnUser()
		{
			var options = new DbContextOptionsBuilder<StudentContext>()
				 .UseInMemoryDatabase("Lebenslauf")
				 .Options;

			using var context = new StudentContext(options);

			 context.Users.Add(new MUser
			 {
			 	User_Id = "gongueg",
			 	Passwort = "dyna160"
			  });

			 await context.SaveChangesAsync();

			var repository = new UserInfo(context);

			var result = await repository.LoginUserAsync("gonguego", "dyna1605");

			Assert.IsNotNull(result);
		}

		[TestMethod]
		public async Task Login_WithCorrectCredentials_ShouldNOTReturnUser()
		{
			var options = new DbContextOptionsBuilder<StudentContext>()
				 .UseInMemoryDatabase("Lebenslauf")
				 .Options;

			using var context = new StudentContext(options);

			 context.Users.Add(new MUser
			 {
			 	User_Id = "gonguego",
			   Passwort = "dyna160"
			 });

			await context.SaveChangesAsync();

			var repository = new UserInfo(context);

			var result = await repository.LoginUserAsync("gongue", "dyna160");

			Assert.IsNotNull(result);
		}

		[TestMethod]
		public async Task LoginUserAsync_WithCorrectCredentials_ReturnsTrue()
		{
			var options = new DbContextOptionsBuilder<StudentContext>()
				 .UseInMemoryDatabase(Guid.NewGuid().ToString())
				 .Options;

			using (var context = new StudentContext(options))
			{
				context.Users.Add(new MUser
				{
					User_Id = "test-user",
					Passwort = "test-password"
				});
				await context.SaveChangesAsync();

				var repository = new UserInfo(context);
				var result = await repository.LoginUserAsync("test-user", "test-password");

				Assert.IsTrue(result);
			}
		}


		[TestMethod]
		public async Task LoginUserAsync_WithIncorrectCredentials_ReturnsFalse()
		{
			var options = new DbContextOptionsBuilder<StudentContext>()
				 .UseInMemoryDatabase(Guid.NewGuid().ToString())
				 .Options;

			using (var context = new StudentContext(options))
			{
				context.Users.Add(new MUser
				{
					User_Id = "test-user",
					Passwort = "test-password"
				});
				await context.SaveChangesAsync();

				var repository = new UserInfo(context);
				var result = await repository.LoginUserAsync("test-user", "wrong-password");

				Assert.IsFalse(result);
			}
		}

	}
}
