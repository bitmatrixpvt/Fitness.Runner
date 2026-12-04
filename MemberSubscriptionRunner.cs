using System.Net.Http.Headers;
using System.Text;

// SELECT* FROM Clubs WHERE Id=17
// SELECT DISTINCT MemberId FROM MemberSubscriptions WHERE SubscriptionPlanId!=36 AND Status = 1 AND ClubId=17 AND SubscriptionStatus IN('CURRENT','NOT_STARTED','FREEZED')

namespace GymAppRunner;
public static class MemberSubscriptionRunner
{
    private static string apiUrl = "https://service9roundksa.bitmatrix.lk/api/MemberSubscriptions";
    private static string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiJzaHJ6aHVzc2FpbkB5YWhvby5jb20iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjEiLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJTeXN0ZW0gQWRtaW5pc3RyYXRvciIsIkxhbmd1YWdlIjoiYXIiLCJVc2VySWQiOiIxIiwiRW1wbG95ZWVJZCI6IjAiLCJDbHViSWRzIjoiMSwyLDMsNiw3LDgsOSwxMiwxNSwxNiwxNywxOCwxOSwyMiwyMywyNCwyNSwyNiwyNywyOCwyOSwzMCwzMSwzMywzNCwzNSwzOSw0MCw0MSw0Miw0Myw0Niw0Nyw0OSw1MCw1MSw1Miw1Myw1NCw1NSw1Niw1Nyw1OCw1OSw2MCw2MSw2Miw2Myw2Niw2Nyw2OCw2OSw3MCw4MCw4MSw4Miw4Myw4NCw4NSw4Niw4Nyw4OCIsIlJvbGVJZCI6IjEiLCJDb21wYW55SWQiOiIxIiwiQXBwbGljYXRpb25JZCI6IjIiLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9naXZlbm5hbWUiOiJTVVBFUiIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL3N1cm5hbWUiOiJBRE1JTiIsImV4cCI6MTc5NjQ0NDA3NSwiaXNzIjoiaHR0cDovLzE1Ny41Ni4xODEuMjMxOjM2MzYiLCJhdWQiOiJodHRwOi8vMTU3LjU2LjE4MS4yMzE6MzYzNyJ9.yYhzjVWM49ieYppeAotl3XyDkRiK-LTyubxjWPxEcTc";
    private static int subscriptionPlanId = 10; // CHANGE
    private static int clubId = 17; // CHANGE
    private static string reason = "SP-4571: Khobar, Rakah (Ladies) branch compensation, Free month to the memberships"; // CHANGE
    private static string subscriptionStartDate = DateTime.Now.ToString("yyyy-MM-dd");

    private static List<int> memberList = new()
    {
650742,
666678,
676575,
1007532,
1011153,
1062251,
1068790,
1069946,
1074401,
1080016,
1086982,
1089584,
1093576,
1099116,
1114062,
1119052,
1138718,
1154027,
1164048,
1168944,
1185634,
1185670,
1191125,
1198482,
1210221,
1213671,
1508243,
1511776,
1522014,
1541703,
1543429,
1543430,
1543857,
1545843,
1545907,
1546579,
1546614,
1546988,
1547032,
1547099,
1547174,
1547182,
1548408,
1551303,
1551460,
1566048
    };

    public static async Task Run()
    {
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        for (int i = 0; i < memberList.Count; i++)
        {
            int memberId = memberList[i];
            Console.WriteLine((i + 1).ToString() + " of " + memberList.Count.ToString() + " : " + memberId.ToString());
            var postData = new StringContent(
            "{\"reason\":\"" + reason + "\",\"paymentMethod\":\"CASH\",\"subscriptionStartDate\":\"" + subscriptionStartDate + "\",\"memberId\":" + memberId + ",\"subscriptionPlanId\":" + subscriptionPlanId + ",\"clubId\":" + clubId + "}",
            Encoding.UTF8,
            "application/json");
            await client.PostAsync(apiUrl, postData);
        }
    }
}
