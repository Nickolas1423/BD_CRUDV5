using BD_CRUDV5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BD_CRUDV5.Controllers
{
    public class EmpleadosController : Controller
    {
        // GET: Empleados
        public ActionResult Index()
        {
            using (DbModels context = new DbModels())
            {
                return View(context.tb_empleados.ToList());
            }
        }

        // GET: Empleados/Details/5
        public ActionResult Details(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.tb_empleados.Where(x => x.id_empleado == id).FirstOrDefault());
            }
        }

        // GET: Empleados/Create
        public ActionResult Create()
        {
                return View();           
        }

        // POST: Empleados/Create
        [HttpPost]
        public ActionResult Create(tb_empleados empleados)
        {
            try
            {
                using (DbModels context = new DbModels())
                {
                    context.tb_empleados.Add(empleados);
                    context.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Empleados/Edit/5
        public ActionResult Edit(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.tb_empleados.Where(x => x.id_empleado == id).FirstOrDefault());
            }
            
        }

        // POST: Empleados/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, tb_empleados empleados)
        {
            try
            {
              using(DbModels context = new DbModels())
                {
                    context.Entry(empleados).State = System.Data.EntityState.Modified;
                    context.SaveChanges();  
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Empleados/Delete/5
        public ActionResult Delete(int id)
        {
            using (DbModels context = new DbModels())
            {
                return View(context.tb_empleados.Where(x => x.id_empleado == id).FirstOrDefault());
            }
        }

        // POST: Empleados/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                using (DbModels context = new DbModels())
                {
                   tb_empleados empleados = context.tb_empleados.Where(x=>x.id_empleado ==id).FirstOrDefault();
                    context.tb_empleados.Remove(empleados);
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
