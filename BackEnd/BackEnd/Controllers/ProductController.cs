using BackEnd.Extensions;
using BackEnd.Filters;
using BackEnd.Models;
using BackEnd.Models.Dtos;
using BackEnd.Resources;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Localization;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BackEnd.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    [MiddlewareFilter(typeof(LocalizationPipeline))]
    public class ProductController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly ILogger<ProductController> _logger;
        private readonly IStringLocalizer<ProductController> _localizer;
        private readonly LocService _locService;
        public ProductController(IConfiguration configuration, ILogger<ProductController> logger , IStringLocalizer<ProductController> localizer, LocService locService)
        {
            _connectionString = configuration.GetConnectionString("DbConnectionString");
            _logger = logger;
            _localizer = localizer;
            _locService = locService;
        }

        // GET: api/<ProductController>
        [HttpGet]
        public async Task<IEnumerable<Product>> Get()
        {
            //throw new Exception("test");
            //_logger.LogTrace("This is a trace log message.");
            var culture = CultureInfo.CurrentCulture.Name;
            //string text = _localizer["Test"];
            //string text2 = _locService.GetLocalizedHtmlString("FogotPassword").Value;



            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@language", culture);
                var rs = await conn.QueryAsync<Product>("Get_Product_All", prams, null,null,CommandType.StoredProcedure);
                return rs;
            }
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}",Name ="Get")]
        public async Task<Product> Get(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@id",id);
                prams.Add("@language", CultureInfo.CurrentCulture.Name);

                var rs = await conn.QueryAsync<Product>("Get_Product_ByID", prams, null, null, CommandType.StoredProcedure);
                return rs.Single();
            }
        }

        // POST api/<ProductController>
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult>  Post([FromBody] Product product)
        {

            using (var conn = new SqlConnection(_connectionString))
            {

                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@name", product.Name);    
                prams.Add("@Content", product.Content);    
                prams.Add("@Description", product.Description);    
                prams.Add("@SeoAlias", product.SeoAlias);
                prams.Add("@SeoDescription", product.SeoDescription);
                prams.Add("@SeoKeyword", product.SeoKeyword);
                prams.Add("@SeoTitle", product.SeoTitle);
                prams.Add("@sku", product.Sku);
                prams.Add("@price", product.Price);
                prams.Add("@discountPrice", product.DiscountPrice);
                prams.Add("@imageUrl", product.ImageUrl);
                prams.Add("@isActive", product.IsActive);
                prams.Add("@language", CultureInfo.CurrentCulture.Name);
                prams.Add("@categoryIds", product.CategoryIds);

                prams.Add("@id", dbType: DbType.Int32, direction: ParameterDirection.Output);
                var rs = await conn.ExecuteAsync("Create_Product", prams, null, null, CommandType.StoredProcedure);
                int newID  = prams.Get<int>("@id");
                return Ok(newID);
            }
            
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        [ValidateModel]
        public async Task<IActionResult> Put(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@id", id);
                prams.Add("@name", product.Name);
                prams.Add("@Content", product.Content);
                prams.Add("@Description", product.Description);
                prams.Add("@SeoAlias", product.SeoAlias);
                prams.Add("@SeoDescription", product.SeoDescription);
                prams.Add("@SeoKeyword", product.SeoKeyword);
                prams.Add("@SeoTitle", product.SeoTitle);
                prams.Add("@sku", product.Sku);
                prams.Add("@price", product.Price);
                prams.Add("@discountPrice", product.DiscountPrice);
                prams.Add("@imageUrl", product.ImageUrl);
                prams.Add("@isActive", product.IsActive);
                prams.Add("@language", CultureInfo.CurrentCulture.Name);
                prams.Add("@categoryIds", product.CategoryIds);

                await conn.ExecuteAsync("Update_Product", prams, null, null, CommandType.StoredProcedure);
                return Ok();
            }
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)

        {
            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@id", id);
                 await conn.ExecuteAsync("Delete_Product_ByID", prams, null, null, CommandType.StoredProcedure);
            }
        }


        // GET api/<ProductController>/5
        [HttpGet("pageging", Name = "GetPaging")]
        public async Task<PageResult<Product>> GetPaging(string? keyworrd,int categoryId,int pageIndex, int pageSize)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var prams = new DynamicParameters();
                prams.Add("@keyword", keyworrd);
                prams.Add("@categoryId", categoryId);
                prams.Add("@pageIndex", pageIndex);
                prams.Add("@pageSize", pageSize);
                prams.Add("@language", CultureInfo.CurrentCulture.Name);
                prams.Add("@totalRow", dbType: DbType.Int32, direction: ParameterDirection.Output);
                var rs = await conn.QueryAsync<Product>("Get_Product_AllPaging", prams, null, null, CommandType.StoredProcedure);

                int totalRow = prams.Get<int>("@totalRow");
                var pageResult =  new PageResult<Product>()
                {
                    Items = rs.ToList(),
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    TotalRow = totalRow
                } ;
                return pageResult;
            }
        }
    }
}
