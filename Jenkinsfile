pipeline {
    agent any

    environment {
        IMAGE_NAME = 'mohamedraf/dotnet-web-app'
        REMOTE_HOST = 'vm2'
        SERVICE_NAME = 'my_dotnet_service'
    }

    stages {
        stage('Checkout') {
            steps {
                git branch: 'main',
                    url: 'https://github.com/YOUR_USERNAME/YOUR_DOTNET_REPO.git'
            }
        }

        stage('Test') {
            steps {
                sh '''
                    set -e
                    dotnet restore JavaWebAppDotNet.sln
                    dotnet test tests/WebApp.Tests/WebApp.Tests.csproj --no-restore --configuration Release
                '''
            }
        }

        stage('Publish') {
            steps {
                sh '''
                    set -e
                    rm -rf publish
                    dotnet publish src/WebApp/WebApp.csproj --no-restore --configuration Release -o publish
                '''
            }
        }

        stage('Build and Push Docker Image') {
            steps {
                withCredentials([
                    usernamePassword(
                        credentialsId: 'dockerhub-credentials',
                        usernameVariable: 'DOCKER_USER',
                        passwordVariable: 'DOCKER_PASS'
                    )
                ]) {
                    sh '''
                        set -e
                        docker build \
                          -t ${IMAGE_NAME}:${BUILD_NUMBER} \
                          -t ${IMAGE_NAME}:latest .

                        echo "$DOCKER_PASS" | docker login \
                          -u "$DOCKER_USER" --password-stdin

                        docker push ${IMAGE_NAME}:${BUILD_NUMBER}
                        docker push ${IMAGE_NAME}:latest
                        docker logout
                    '''
                }
            }
        }

        stage('Deploy to Swarm') {
            steps {
                sshagent(credentials: ['vm2-ssh-key']) {
                    sh '''
                        ssh ${REMOTE_HOST} "
                          set -e
                          docker pull ${IMAGE_NAME}:${BUILD_NUMBER}
                          if docker service inspect ${SERVICE_NAME} >/dev/null 2>&1; then
                            docker service update --image ${IMAGE_NAME}:${BUILD_NUMBER} ${SERVICE_NAME}
                          else
                            docker service create --name ${SERVICE_NAME} -p 8080:8080 ${IMAGE_NAME}:${BUILD_NUMBER}
                          fi
                        "
                    '''
                }
            }
        }
    }
}