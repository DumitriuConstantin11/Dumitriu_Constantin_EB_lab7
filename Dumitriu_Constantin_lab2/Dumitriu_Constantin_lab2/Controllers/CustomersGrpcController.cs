using Dumitriu_Constantin_lab2.Models;
using Grpc.Net.Client;
using GrpcCustomersService;
using Microsoft.AspNetCore.Mvc;

namespace Dumitriu_Constantin_lab2.Controllers
{
    public class CustomersGrpcController : Controller
    {
        private readonly GrpcChannel channel;
        public CustomersGrpcController()
        {
            channel = GrpcChannel.ForAddress("https://localhost:7006");
        }
        [HttpGet]
        public IActionResult Index()
        {
            var client = new CustomerService.CustomerServiceClient(channel);
            CustomerList cust = client.GetAll(new Empty());
            return View(cust);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Dumitriu_Constantin_lab2.Models.Customer customer)
        {
            if(ModelState.IsValid)
            {
                var client = new CustomerService.CustomerServiceClient(channel);
                var customerGrpc = new GrpcCustomersService.Customer
                {
                    CustomerId = customer.CustomerID,
                    Name = customer.Name,
                    Adress = customer.Address,
                    Birthdate = customer.BirthDate.ToString("yyyy-MM-dd")
                };

                var createdCustomer = client.Insert(customerGrpc);

                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        public IActionResult Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var client = new CustomerService.CustomerServiceClient(channel);
            GrpcCustomersService.Customer customer = client.Get(new CustomerId() { Id = (int)id });

            if(customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new CustomerService.CustomerServiceClient(channel);
            Empty response = client.Delete(new CustomerId()
            {
                Id = id
            });
            return RedirectToAction(nameof(Index));
        }

        // GET: CustomersGrpc/Edit/5
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = new CustomerService.CustomerServiceClient(channel);

            var grpcCustomer = client.Get(new CustomerId { Id = (int)id });

            if (grpcCustomer == null)
            {
                return NotFound();
            }

            var modelCustomer = new Dumitriu_Constantin_lab2.Models.Customer
            {
                CustomerID = grpcCustomer.CustomerId,
                Name = grpcCustomer.Name,
                Address = grpcCustomer.Adress,
                BirthDate = DateTime.Parse(grpcCustomer.Birthdate)
            };

            return View(modelCustomer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Dumitriu_Constantin_lab2.Models.Customer customer)
        {
            if (id != customer.CustomerID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var client = new CustomerService.CustomerServiceClient(channel);

                var grpcRequest = new GrpcCustomersService.Customer
                {
                    CustomerId = customer.CustomerID,
                    Name = customer.Name,
                    Adress = customer.Address,
                    Birthdate = customer.BirthDate.ToString("yyyy-MM-dd")
                };

                try
                {
                    client.Update(grpcRequest);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Unable to save changes via gRPC: " + ex.Message);
                    return View(customer);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
    }
}
