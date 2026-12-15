using Hamstra.Core.Models;
using Hamstra.Core.Results;
using Hamstra.Core.Services;

namespace Hamstra.Tests.Services;

public class UserServiceTests
{
	[Fact]
	public void Login_To_Newly_Registered_User_Returns_Success()
	{
		// ARRANGE
		// The cool thing here is that the core service can use a fake repo.
		// The repo we're passing does NOT use SQL, it's all in ram!
		var fakeRepo = new FakeUserRepository();
		var userService = new UserService(fakeRepo);

		const string USERNAME = "TestMannen26";
		const string PASSWORD = "TestLösenordMedUtf-8";

		var request = new RegisterUserRequest(
			Username: USERNAME,
			Password: PASSWORD,
			FirstName: "Test",
			LastName: "Mannen",
			Address: "TestGatan 12, 505 57 Borås",
			Email: "tm@skola.se",
			SSN: "199712090010"
		);

		// ACT
		var registerResult = userService.RegisterUser(request);
		var loginResult = userService.Login(USERNAME, PASSWORD);

		// ASSERT
		Assert.Equal(ResponseStatus.Success, registerResult.Status);
		Assert.Equal(ResponseStatus.Success, loginResult.Status);
	}

	[Fact]
	public void Login_With_Wrong_Password_Returns_Failed()
	{
		// ARRANGE
		// The cool thing here is that the core service can use a fake repo.
		// The repo we're passing does NOT use SQL, it's all in ram!
		var fakeRepo = new FakeUserRepository();
		var userService = new UserService(fakeRepo);

		const string USERNAME = "TestKillen";
		const string PASSWORD = "TestLösenordMedUtf-8_Pw2";

		var request = new RegisterUserRequest(
			Username: USERNAME,
			Password: PASSWORD,
			FirstName: "Test",
			LastName: "Mannen",
			Address: "TestGatan 12, 505 57 Borås",
			Email: "tm2@skola.se",
			SSN: "199712100010"
		);

		// ACT
		var badLoginResult = userService.Login(USERNAME, PASSWORD + "aaa");

		// ASSERT
		Assert.Equal(ResponseStatus.Failed, badLoginResult.Status);
	}
}