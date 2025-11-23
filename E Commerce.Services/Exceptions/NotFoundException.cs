using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Exceptions
{
    public abstract class NotFoundException(string Message) : Exception(Message)
    {
       
    }

    public sealed class ProductNotFoundException(int id) : NotFoundException($"Product with Id {id} not found.")
    {

    }
    public sealed class BasketNotFoundException(int id) : NotFoundException($" Basket with Id {id} not found.")
    {

    }
}
