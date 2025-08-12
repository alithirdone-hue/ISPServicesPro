#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p f7dce834-e9b2-483e-9cc0-e5d4b6a9d7b8 -t
    fi
    cd ../
fi

docker-compose up -d
