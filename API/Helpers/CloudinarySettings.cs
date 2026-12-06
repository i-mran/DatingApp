using API.DTOs;
using API.Entities;
using AutoMapper;
using Entities;
using Extensions;

namespace API.Helpers;

public class CloudinarySettings
{
    public string CloudName { get; set; }
    public string ApiKey { get; set; }
    public string ApiSecret { get; set; }
}   
