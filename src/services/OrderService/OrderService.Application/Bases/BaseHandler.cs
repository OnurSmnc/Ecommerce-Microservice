using System;
using System.Collections.Generic;
using System.Text;
using OrderService.Application.Interfaces;
using OrderService.Application.Interfaces.UnitOfWork;

namespace OrderService.Application.Bases
{
    public class BaseHandler
    {
        private readonly IMapper _mapper;
        protected IUnitOfWork UnitOfWork { get; }
        public BaseHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            this._mapper = mapper;
            UnitOfWork = unitOfWork;
        }
    }
}
