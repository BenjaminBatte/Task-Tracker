using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Controllers;
using TaskTracker.Core.Entity;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.DTOs;

namespace TaskTracker.Tests
{
    public class TasksControllerTests
    {
        private Mock<ITaskRepository> _mockRepo = null!;
        private TasksController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<ITaskRepository>();
            _controller = new TasksController(_mockRepo.Object);
        }

        [Test]
        public void GetAll_ShouldReturnOk_WithTasks()
        {
            // Arrange
            var tasks = new List<TaskItem> { new TaskItem("Test", "Desc") };
            _mockRepo.Setup(r => r.GetAll()).Returns(tasks);

            // Act
            var result = _controller.GetAll();

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult?.Value, Is.EqualTo(tasks));
        }

        [Test]
        public void Add_ShouldReturnCreated_WithTask()
        {
            // Arrange
            var dto = new TaskItemDto("New Task", "Desc");
            var task = new TaskItem(dto.Title, dto.Description);
            _mockRepo.Setup(r => r.Add(It.IsAny<TaskItem>())).Returns(task);

            // Act
            var result = _controller.Add(dto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
            var created = result.Result as CreatedAtActionResult;
            
            Assert.That(created, Is.Not.Null); // Fixed: Changed from Assert.NotNull
            var returnedTask = created?.Value as TaskItem;
            Assert.That(returnedTask?.Title, Is.EqualTo("New Task"));
        }

        [Test]
        public void Complete_ShouldReturnNotFound_WhenTaskDoesNotExist()
        {
            // Arrange
            var fakeId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetById(fakeId)).Returns((TaskItem?)null);

            // Act
            var result = _controller.Complete(fakeId);

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Complete_ShouldMarkTaskComplete_WhenTaskExists()
        {
            // Arrange
            var task = new TaskItem("Do this", "Something");
            _mockRepo.Setup(r => r.GetById(task.Id)).Returns(task);

            // Act
            var result = _controller.Complete(task.Id);

            // Assert
            Assert.That(result, Is.InstanceOf<NoContentResult>());
            Assert.That(task.IsCompleted, Is.True);
            _mockRepo.Verify(r => r.Update(task), Times.Once);
        }
    }
}