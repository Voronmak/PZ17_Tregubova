using PZ17_Tregubova.DTOs;
using PZ17_Tregubova.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Mappings
{
    public static class MappingExtensions
    {
        public static MemberDto ToDto(this Member member)
        {
            return new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Role = member.Role
            };
        }

        public static Member ToModel(this CreateMemberDto dto)
        {
            return new Member
            {
                FullName = dto.FullName,
                Role = dto.Role
            };
        }

        public static void UpdateModel(
            this Member member,
            UpdateMemberDto dto)
        {
            member.FullName = dto.FullName;
            member.Role = dto.Role;
        }

        public static RoomDto ToDto(this Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Description = room.Description
            };
        }

        public static Room ToModel(this CreateRoomDto dto)
        {
            return new Room
            {
                Name = dto.Name,
                Description = dto.Description
            };
        }

        public static void UpdateModel(
            this Room room,
            UpdateRoomDto dto)
        {
            room.Name = dto.Name;
            room.Description = dto.Description;
        }

        public static TaskDto ToDto(this Models.Task task)
        {
            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                DueDate = task.DueDate,
                RoomId = task.RoomId
            };
        }

        public static Models.Task ToModel(this CreateTaskDto dto)
        {
            return new Models.Task
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                DueDate = dto.DueDate,
                RoomId = dto.RoomId
            };
        }

        public static void UpdateModel(
            this Models.Task task,
            UpdateTaskDto dto)
        {
            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;
            task.DueDate = dto.DueDate;
            task.RoomId = dto.RoomId;
        }

        public static ExecutionDto ToDto(this Execution execution)
        {
            return new ExecutionDto
            {
                Id = execution.Id,
                TaskId = execution.TaskId,
                MemberId = execution.MemberId,
                ExecutedAt = execution.ExecutedAt,
                Comment = execution.Comment
            };
        }

        public static Execution ToModel(this CreateExecutionDto dto)
        {
            return new Execution
            {
                TaskId = dto.TaskId,
                MemberId = dto.MemberId,
                ExecutedAt = dto.ExecutedAt,
                Comment = dto.Comment
            };
        }

        public static void UpdateModel(
            this Execution execution,
            UpdateExecutionDto dto)
        {
            execution.TaskId = dto.TaskId;
            execution.MemberId = dto.MemberId;
            execution.ExecutedAt = dto.ExecutedAt;
            execution.Comment = dto.Comment;
        }
    }
}
