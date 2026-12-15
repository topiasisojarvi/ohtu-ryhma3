*** Settings ***
Library    Process
Library    OperatingSystem

Test Setup    Valmistele testiymparisto

*** Variables ***
${TEST_ROOT}    ${OUTPUT DIR}${/}robot-test-run
${APP_DIR}      ${TEST_ROOT}${/}src${/}bin${/}Debug${/}net11.0
${DATA_DIR}     ${TEST_ROOT}${/}data
${DATA_FILE}    ${DATA_DIR}${/}lahteet.txt
${SOURCE_APP_DIR}    ${CURDIR}${/}..${/}..${/}src${/}bin${/}Debug${/}net11.0

*** Test Cases ***
Lahteen lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}1${\n}Robot-testikirja${\n}Testitekija${\n}${\n}2024${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Robot-testikirja|Testitekija|2024|

Uusi lahde saa seuraavan IDn
    ${syote}=    Set Variable
    ...    ${\n}1${\n}1${\n}Toinen testikirja${\n}Toinen tekija${\n}${\n}2023${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    ID: 2

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Toinen testikirja|Toinen tekija|2023|

Usean tekijan lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}1${\n}Usean tekijan kirja${\n}Matti Meikalainen${\n}Liisa Virtanen${\n}${\n}2024${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Usean tekijan kirja|Matti Meikalainen, Liisa Virtanen|2024|

Tagien lisaaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}1${\n}1${\n}Tagitestikirja${\n}Tagien testaaja${\n}${\n}2024${\n}ohjelmointi${\n}testaus${\n}${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}

    Should Be Equal As Integers    ${tulos.rc}    0

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|Kirja|Tagitestikirja|Tagien testaaja|2024|#ohjelmointi, #testaus

DOI lahteen hakeminen ja tallentaminen onnistuu
    ${syote}=    Set Variable
    ...    ${\n}2${\n}10.1038/nature12373${\n}${\n}y${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}
    ...    timeout=60s

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Nimi:
    Should Contain    ${tulos.stdout}    Tekijät:
    Should Contain    ${tulos.stdout}    Lähde on lisätty

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Contain    ${sisalto}    2|

DOI lahteen tagit tallentuvat
    ${syote}=    Set Variable
    ...    ${\n}2${\n}10.1038/nature12373${\n}ohjelmointi${\n}testaus${\n}${\n}y${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}
    ...    timeout=60s

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Lähde on lisätty

    ${sisalto}=    Get File    ${DATA_FILE}
    ${odotettu}=    Evaluate    chr(35) + "ohjelmointi, " + chr(35) + "testaus"
    Should Contain    ${sisalto}    ${odotettu}

DOI lahteen lisaamisen voi peruuttaa
    ${syote}=    Set Variable
    ...    ${\n}2${\n}10.1038/nature12373${\n}${\n}n${\n}

    ${tulos}=    Run Process
    ...    dotnet
    ...    ${DLL}
    ...    stdin=${syote}
    ...    cwd=${APP_DIR}
    ...    timeout=60s

    Should Be Equal As Integers    ${tulos.rc}    0
    Should Contain    ${tulos.stdout}    Lähdettä ei lisätty.

    ${sisalto}=    Get File    ${DATA_FILE}
    Should Not Contain    ${sisalto}    2|

*** Keywords ***
Valmistele testiymparisto
    ${source_dll}=    Normalize Path
    ...    ${SOURCE_APP_DIR}${/}miniproji.dll
    File Should Exist    ${source_dll}

    Create Directory    ${APP_DIR}
    Copy Files    ${SOURCE_APP_DIR}${/}*    ${APP_DIR}
    Create Directory    ${DATA_DIR}

    ${dll}=    Normalize Path    ${APP_DIR}${/}miniproji.dll
    Set Suite Variable    ${DLL}    ${dll}
    File Should Exist    ${DLL}

    ${olemassa}=    Run Keyword And Return Status
    ...    File Should Exist    ${DATA_FILE}

    IF    ${olemassa}
        Remove File    ${DATA_FILE}
    END

    Create File    ${DATA_FILE}
    ...    1|Kirja|Vanha kirja|Vanha tekija|2020|${\n}