using DataAccessLayer.Common;
using Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        IEnumerable<RoomInformation> GetAll();
        RoomInformation? GetById(int id);
        RoomInformation? GetByRoomNumber(string roomNumber); 
        RepositoryResult<RoomInformation> Add(RoomInformation entity);
        RepositoryResult<RoomInformation> Update(RoomInformation entity);
        RepositoryResult<bool> Delete(int id);
    }
}