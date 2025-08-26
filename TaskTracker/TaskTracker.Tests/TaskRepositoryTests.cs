using NUnit.Framework;
using Moq;
using TaskTracker.Core.Entity;
using TaskTracker.Core.Interfaces;

namespace TaskTracker.Tests
{
    public class TaskRepositoryTests
    {
        private Mock<ITaskRepository> _mockRepo = null!;
        private ITaskRepository _repository = null!;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<ITaskRepository>();
            _repository = _mockRepo.Object;
        }

        [Test]
        public void GetAll_ShouldReturnTasksFromRepository()
        {
            // Arrange
            var expectedTasks = new List<TaskItem> { new TaskItem("Test", "Desc") };
            _mockRepo.Setup(r => r.GetAll()).Returns(expectedTasks);

            // Act
            var result = _repository.GetAll();

            // Assert
            Assert.That(result, Is.EqualTo(expectedTasks));
            _mockRepo.Verify(r => r.GetAll(), Times.Once);
        }

        [Test]
        public void Add_ShouldCallRepositoryAdd()
        {
            // Arrange
            var task = new TaskItem("Test Task", "Description");
            _mockRepo.Setup(r => r.Add(It.IsAny<TaskItem>())).Returns(task);

            // Act
            var result = _repository.Add(task);

            // Assert
            Assert.That(result, Is.EqualTo(task));
            _mockRepo.Verify(r => r.Add(task), Times.Once);
        }

        [Test]
        public void GetById_ShouldCallRepositoryGetById()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var expectedTask = new TaskItem("Test", "Desc");
            _mockRepo.Setup(r => r.GetById(taskId)).Returns(expectedTask);

            // Act
            var result = _repository.GetById(taskId);

            // Assert
            Assert.That(result, Is.EqualTo(expectedTask));
            _mockRepo.Verify(r => r.GetById(taskId), Times.Once);
        }

        [Test]
        public void Update_ShouldCallRepositoryUpdate()
        {
            // Arrange
            var task = new TaskItem("Test", "Desc");

            // Act
            _repository.Update(task);

            // Assert
            _mockRepo.Verify(r => r.Update(task), Times.Once);
        }

        [Test]
        public void Delete_ShouldCallRepositoryDelete()
        {
            // Arrange
            var taskId = Guid.NewGuid();

            // Act
            _repository.Delete(taskId);

            // Assert
            _mockRepo.Verify(r => r.Delete(taskId), Times.Once);
        }

        [Test]
        public void GetById_ShouldReturnNull_WhenRepositoryReturnsNull()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetById(taskId)).Returns((TaskItem?)null);

            // Act
            var result = _repository.GetById(taskId);

            // Assert
            Assert.That(result, Is.Null);
            _mockRepo.Verify(r => r.GetById(taskId), Times.Once);
        }
    }
}