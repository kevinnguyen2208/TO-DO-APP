using Microsoft.EntityFrameworkCore;
using todo_api.Data;
using todo_api.Models;
using todo_api.Repositories;
using Assert = Xunit.Assert;

namespace todo_unittests
{
    public class SystemTest : IDisposable
    {
        private readonly AppDbContext _context;
        private readonly SystemRepository _repository;

        public SystemTest()
        {
            // Setup in-memory database for testing
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repository = new SystemRepository(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        /// <summary>
        /// Verifies that GetAllTasks returns an empty array when no tasks exist in the database.
        /// </summary>
        [Fact]
        public async Task GetAllTasks_ReturnsEmptyArray_WhenNoTasksExist()
        {
            // Act
            var result = await _repository.GetAllTasks();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        /// <summary>
        /// Verifies that GetAllTasks returns all tasks ordered by CreatedOn in descending order (most recent first).
        /// </summary>
        [Fact]
        public async Task GetAllTasks_ReturnsAllTasks_OrderedByCreatedOnDescending()
        {
            // Arrange
            var task1 = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Task 1",
                CreatedOn = DateTime.UtcNow.AddHours(-2),
                Priority = Priority.Low
            };
            var task2 = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Task 2",
                CreatedOn = DateTime.UtcNow.AddHours(-1),
                Priority = Priority.Medium
            };
            var task3 = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Task 3",
                CreatedOn = DateTime.UtcNow,
                Priority = Priority.High
            };

            await _context.Tasks.AddRangeAsync(task1, task2, task3);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllTasks();

            // Assert
            Assert.Equal(3, result.Length);
            Assert.Equal(task3.Id, result[0].Id); // Most recent first
            Assert.Equal(task2.Id, result[1].Id);
            Assert.Equal(task1.Id, result[2].Id); // Oldest last
        }

        /// <summary>
        /// Verifies that AddTask successfully adds a task to the database and returns true.
        /// </summary>
        [Fact]
        public async Task AddTask_ReturnsTrue_WhenTaskIsAddedSuccessfully()
        {
            // Arrange
            var task = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Test Description",
                CreatedOn = DateTime.UtcNow,
                Priority = Priority.Medium
            };

            // Act
            var result = await _repository.AddTask(task);

            // Assert
            Assert.True(result);
            var savedTask = await _context.Tasks.FindAsync(task.Id);
            Assert.NotNull(savedTask);
            Assert.Equal(task.Description, savedTask.Description);
        }

        /// <summary>
        /// Verifies that AddTask automatically generates a new GUID when the task ID is empty.
        /// </summary>
        [Fact]
        public async Task AddTask_GeneratesId_WhenIdIsEmpty()
        {
            // Arrange
            var task = new TaskDetails
            {
                Id = Guid.Empty,
                Description = "Task without ID",
                CreatedOn = DateTime.UtcNow,
                Priority = Priority.Low
            };

            // Act
            var result = await _repository.AddTask(task);

            // Assert
            Assert.True(result);
            Assert.NotEqual(Guid.Empty, task.Id);
            var savedTask = await _context.Tasks.FirstOrDefaultAsync();
            Assert.NotNull(savedTask);
            Assert.Equal(task.Id, savedTask.Id);
        }

        /// <summary>
        /// Verifies that AddTask automatically sets the CreatedOn timestamp when it's not provided.
        /// </summary>
        [Fact]
        public async Task AddTask_SetsCreatedOn_WhenNotProvided()
        {
            // Arrange
            var task = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Task without CreatedOn",
                Priority = Priority.High
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await _repository.AddTask(task);

            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.True(result);
            Assert.NotEqual(default, task.CreatedOn);
            Assert.True(task.CreatedOn >= beforeAdd && task.CreatedOn <= afterAdd);
        }

        /// <summary>
        /// Verifies that DeleteTasks successfully deletes the specified tasks and returns true.
        /// </summary>
        [Fact]
        public async Task DeleteTasks_ReturnsTrue_WhenTasksAreDeletedSuccessfully()
        {
            // Arrange
            var task1 = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 1", CreatedOn = DateTime.UtcNow, Priority = Priority.Low };
            var task2 = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 2", CreatedOn = DateTime.UtcNow, Priority = Priority.Medium };
            var task3 = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 3", CreatedOn = DateTime.UtcNow, Priority = Priority.High };

            await _context.Tasks.AddRangeAsync(task1, task2, task3);
            await _context.SaveChangesAsync();

            var idsToDelete = new[] { task1.Id, task2.Id };

            // Act
            var result = await _repository.DeleteTasks(idsToDelete);

            // Assert
            Assert.True(result);
            var remainingTasks = await _context.Tasks.ToListAsync();
            Assert.Single(remainingTasks);
            Assert.Equal(task3.Id, remainingTasks[0].Id);
        }

        /// <summary>
        /// Verifies that DeleteTasks returns false when the IDs array is null.
        /// </summary>
        [Fact]
        public async Task DeleteTasks_ReturnsFalse_WhenIdsArrayIsNull()
        {
            // Act
            var result = await _repository.DeleteTasks(null);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Verifies that DeleteTasks returns false when the IDs array is empty.
        /// </summary>
        [Fact]
        public async Task DeleteTasks_ReturnsFalse_WhenIdsArrayIsEmpty()
        {
            // Act
            var result = await _repository.DeleteTasks(Array.Empty<Guid>());

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Verifies that DeleteTasks returns false when none of the provided IDs match existing tasks.
        /// </summary>
        [Fact]
        public async Task DeleteTasks_ReturnsFalse_WhenNoTasksMatchIds()
        {
            // Arrange
            var task = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 1", CreatedOn = DateTime.UtcNow, Priority = Priority.Low };
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();

            var nonExistentIds = new[] { Guid.NewGuid(), Guid.NewGuid() };

            // Act
            var result = await _repository.DeleteTasks(nonExistentIds);

            // Assert
            Assert.False(result);
            var remainingTasks = await _context.Tasks.ToListAsync();
            Assert.Single(remainingTasks); // Original task still exists
        }

        /// <summary>
        /// Verifies that DeleteTasks deletes only the matching tasks when some IDs exist and some don't.
        /// </summary>
        [Fact]
        public async Task DeleteTasks_DeletesOnlyMatchingTasks_WhenSomeIdsDoNotExist()
        {
            // Arrange
            var task1 = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 1", CreatedOn = DateTime.UtcNow, Priority = Priority.Medium };
            var task2 = new TaskDetails { Id = Guid.NewGuid(), Description = "Task 2", CreatedOn = DateTime.UtcNow, Priority = Priority.High };

            await _context.Tasks.AddRangeAsync(task1, task2);
            await _context.SaveChangesAsync();

            var idsToDelete = new[] { task1.Id, Guid.NewGuid() }; // One valid, one invalid

            // Act
            var result = await _repository.DeleteTasks(idsToDelete);

            // Assert
            Assert.True(result); // Should succeed because at least one task was deleted
            var remainingTasks = await _context.Tasks.ToListAsync();
            Assert.Single(remainingTasks);
            Assert.Equal(task2.Id, remainingTasks[0].Id);
        }

        /// <summary>
        /// Verifies that AddTask correctly maintains data integrity for all task properties.
        /// </summary>
        [Fact]
        public async Task AddTask_MaintainsDataIntegrity_WithAllProperties()
        {
            // Arrange
            var task = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "This is a detailed description",
                CreatedOn = DateTime.UtcNow,
                Priority = Priority.High
            };

            // Act
            var result = await _repository.AddTask(task);

            // Assert
            Assert.True(result);
            var savedTask = await _context.Tasks.FindAsync(task.Id);
            Assert.NotNull(savedTask);
            Assert.Equal(task.Description, savedTask.Description);
            Assert.Equal(task.CreatedOn, savedTask.CreatedOn);
            Assert.Equal(task.Priority, savedTask.Priority);
        }

        /// <summary>
        /// Verifies that AddTask correctly handles and persists all priority levels (Low, Medium, High).
        /// </summary>
        [Fact]
        public async Task AddTask_HandlesAllPriorityLevels()
        {
            // Arrange
            var lowPriorityTask = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Low priority task",
                Priority = Priority.Low
            };
            var mediumPriorityTask = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "Medium priority task",
                Priority = Priority.Medium
            };
            var highPriorityTask = new TaskDetails
            {
                Id = Guid.NewGuid(),
                Description = "High priority task",
                Priority = Priority.High
            };

            // Act
            await _repository.AddTask(lowPriorityTask);
            await _repository.AddTask(mediumPriorityTask);
            await _repository.AddTask(highPriorityTask);

            // Assert
            var allTasks = await _context.Tasks.ToListAsync();
            Assert.Equal(3, allTasks.Count);
            Assert.Contains(allTasks, t => t.Priority == Priority.Low);
            Assert.Contains(allTasks, t => t.Priority == Priority.Medium);
            Assert.Contains(allTasks, t => t.Priority == Priority.High);
        }
    }
}