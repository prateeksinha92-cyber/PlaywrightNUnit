using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightNUnit.Utils;

public class ApiHelper
{
    private readonly IAPIRequestContext requestContext;

    public ApiHelper(IAPIRequestContext context)
    {
        requestContext = context;
    }

    // GET Method
    public async Task<IAPIResponse> GetRequest(string url)
    {
        return await requestContext.GetAsync(url);
    }

    // POST Method
    public async Task<IAPIResponse> PostRequest(string url, object data)
    {
        return await requestContext.PostAsync(url,
            new()
            {
                DataObject = data
            });
    }

    // PUT Method
    public async Task<IAPIResponse> PutRequest(string url, object data)
    {
        return await requestContext.PutAsync(url,
            new()
            {
                DataObject = data
            });
    }

    // DELETE Method
    public async Task<IAPIResponse> DeleteRequest(string url)
    {
        return await requestContext.DeleteAsync(url);
    }
}