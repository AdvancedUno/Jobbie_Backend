#!/bin/bash

# To build and push to Docker. Run: ./scripts/build_and_push.sh
# Replace ritsth to your Docker Desktop username

# Build and push JobService.Api
docker build -t ritsth/jobserviceapi:latest -f JobService/src/JobService.Api/Dockerfile ./
docker push ritsth/jobserviceapi:latest

# Build and push JobService.Grpc
docker build -t ritsth/jobservicegrpc:latest -f JobService/src/JobService.Grpc/Dockerfile ./
docker push ritsth/jobservicegrpc:latest

# Build and push ListingService
docker build -t ritsth/listingservice:latest -f ListingService/src/Dockerfile ./
docker push ritsth/listingservice:latest

# Build and push AdminService.Api
docker build -t ritsth/adminserviceapi:latest -f AdminService/src/AdminService/Dockerfile ./
docker push ritsth/adminserviceapi:latest

# Build and push AdminService.Grpc
docker build -t ritsth/adminservicegrpc:latest -f AdminService/src/AdminGrpcService/Dockerfile ./
docker push ritsth/adminservicegrpc:latest

echo "All images built and pushed successfully!"