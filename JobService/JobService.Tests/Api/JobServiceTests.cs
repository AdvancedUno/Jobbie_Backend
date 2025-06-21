using System;
using System.Collections.Generic;
using JobService.Domain.Entities;
using JobService.Domain.Repositories;
using JobService.Domain.Services;
using JobService.Api.Services;
using Moq;
using Xunit;

namespace JobService.Api.Tests.Services
{
    public class JobControlServiceTests
    {
        private readonly Mock<IJobRepository> _mockJobRepository;
        private readonly JobControlService _jobControlService;

        public JobControlServiceTests()
        {
            _mockJobRepository = new Mock<IJobRepository>();
            _jobControlService = new JobControlService(_mockJobRepository.Object);
        }

        [Fact]
        public void JobControlService_CreateJob_ReturnsJob()
        {
            // Arrange
            var newJob = new Job
            {
                Title = "Test Job",
                Description = "Test Description",
                OwnerId = "user1"
            };

            _mockJobRepository.Setup(x => x.InsertJob(It.IsAny<Job>()))
                .Returns((Job j) => j);

            // Act
            var result = _jobControlService.CreateJob(newJob);

            // Assert
            Assert.Equal("Pending", result.Status);
            Assert.NotEmpty(result.JobId);

            //Verifies that InsertJob was called on the mock repository once as expected
            _mockJobRepository.Verify(x => x.InsertJob(It.IsAny<Job>()), Times.Once);
        }

        [Fact]
        public void JobControlService_GetJobById_ReturnsJob()
        {
            // Arrange
            var jobId = Guid.NewGuid().ToString();
            var expectedJob = new Job { JobId = jobId };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns(expectedJob);

            // Act
            var result = _jobControlService.GetJobById(jobId);

            // Assert
            Assert.Equal(expectedJob, result);
            _mockJobRepository.Verify(x => x.GetById(jobId), Times.Once);
        }

        [Fact]
        public void JobControlService_GetJobById_ReturnsNull()
        {
            // Arrange
            var jobId = "nonexistent";

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns((Job)null);

            // Act
            var result = _jobControlService.GetJobById(jobId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void JobControlService_GetAllJobs_ReturnsAllJobs()
        {
            // Arrange
            var expectedJobs = new List<Job>
            {
                new Job { JobId = "1" },
                new Job { JobId = "2" }
            };

            _mockJobRepository.Setup(x => x.GetAll())
                .Returns(expectedJobs);

            // Act
            var result = _jobControlService.GetAllJobs();

            // Assert
            Assert.Equal(expectedJobs, result);
            _mockJobRepository.Verify(x => x.GetAll(), Times.Once);
        }

        [Fact]
        public void JobControlService_GetJobsByStatus_ReturnsFilteredJobs()
        {
            // Arrange
            var status = "Approved";
            var expectedJobs = new List<Job>
            {
                new Job { JobId = "1", Status = status },
                new Job { JobId = "2", Status = status }
            };

            _mockJobRepository.Setup(x => x.GetByStatus(status))
                .Returns(expectedJobs);

            // Act
            var result = _jobControlService.GetJobsByStatus(status);

            // Assert
            Assert.Equal(expectedJobs, result);
            _mockJobRepository.Verify(x => x.GetByStatus(status), Times.Once);
        }

        [Fact]
        public void JobControlService_UpdateJob_ReturnsUpdatedJobWhenAuthorized()
        {
            // Arrange
            var jobId = "123";
            var ownerId = "user1";
            var existingJob = new Job { JobId = jobId, OwnerId = ownerId };
            var updatedJob = new Job 
            { 
                JobId = jobId, 
                OwnerId = ownerId,
                Title = "Updated Title",
                Description = "Updated Description",
                Status = "Approved"
            };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns(existingJob);
            _mockJobRepository.Setup(x => x.UpdateJob(updatedJob))
                .Returns(updatedJob);

            // Act
            var result = _jobControlService.UpdateJob(updatedJob, ownerId);

            // Assert
            Assert.Equal(updatedJob, result);
            _mockJobRepository.Verify(x => x.UpdateJob(updatedJob), Times.Once);
        }

        [Fact]
        public void JobControlService_UpdateJob_ReturnsNullWhenJobNotFound()
        {
            // Arrange
            var jobId = "nonexistent";
            var updatedJob = new Job { JobId = jobId, OwnerId = "user1" };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns((Job)null);

            // Act
            var result = _jobControlService.UpdateJob(updatedJob, "user1");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void JobControlService_UpdateJob_ThrowsWhenUnauthorized()
        {
            // Arrange
            var jobId = "123";
            var existingJob = new Job { JobId = jobId, OwnerId = "user1" };
            var updatedJob = new Job { JobId = jobId, OwnerId = "user1" };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns(existingJob);

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => 
                _jobControlService.UpdateJob(updatedJob, "user2"));
        }

        [Fact]
        public void JobControlService_DeleteJob_DeletesJobWhenAuthorized()
        {
            // Arrange
            var jobId = "123";
            var ownerId = "user1";
            var existingJob = new Job { JobId = jobId, OwnerId = ownerId };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns(existingJob);

            // Act
            _jobControlService.DeleteJob(jobId, ownerId);

            // Assert
            _mockJobRepository.Verify(x => x.DeleteJob(jobId), Times.Once);
        }

        [Fact]
        public void JobControlService_DeleteJob_JobNotFound()
        {
            // Arrange
            var jobId = "nonexistent";
            var ownerId = "user1";

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns((Job)null);

            // Act
            _jobControlService.DeleteJob(jobId, ownerId);

            // Assert
            _mockJobRepository.Verify(x => x.DeleteJob(jobId), Times.Never);
        }

        [Fact]
        public void JobControlService_DeleteJob_ThrowsWhenUnauthorized()
        {
            // Arrange
            var jobId = "123";
            var ownerId = "user1";
            var existingJob = new Job { JobId = jobId, OwnerId = ownerId };

            _mockJobRepository.Setup(x => x.GetById(jobId))
                .Returns(existingJob);

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => 
                _jobControlService.DeleteJob(jobId, "user2"));
        }
    }
}