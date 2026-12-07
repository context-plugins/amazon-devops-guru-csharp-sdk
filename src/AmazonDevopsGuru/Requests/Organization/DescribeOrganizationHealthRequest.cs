using AmazonDevopsGuru.Models;

namespace AmazonDevopsGuru.Requests.Organization;

/// <summary>
/// The inputs of the DescribeOrganizationHealth operation.
/// </summary>
public sealed record DescribeOrganizationHealthRequest
{
    public OrganizationHealthRequest? Body { get; init; }
}
