create table dbo.AlertMessageRecords
(
    Id                uniqueidentifier not null,
    RetrievedAt       datetimeoffset   not null,
    SentAt            datetimeoffset,
    Processed         bit              not null,
    InternetMessageId nvarchar(400)    not null,
    IsValid           bit,
    InvalidReason     nvarchar(4000),
    RecordCreatedAt   datetimeoffset   not null,
    RecordUpdatedAt   datetimeoffset   not null,
    AlertMessage      nvarchar(max)    not null,
    constraint PK_AlertMessageRecords
        primary key (Id)
);

create table dbo.AlertRecords
(
    Id                   uniqueidentifier not null,
    Alert                nvarchar(max)    not null,
    IsValid              bit              not null,
    AsDraft              bit              not null,
    BulletinId           int,
    IsDeliverySuccessful bit,
    ErrorCode            nvarchar(400),
    ErrorMessages        nvarchar(max),
    RecordCreatedAt      datetimeoffset   not null,
    RecordUpdatedAt      datetimeoffset   not null,
    AlertMessageRecordId uniqueidentifier,
    Bulletin             nvarchar(max),
    constraint PK_AlertRecords
        primary key (Id),
    constraint FK_AlertRecords_AlertMessageRecords_AlertMessageRecordId
        foreign key (AlertMessageRecordId) references dbo.AlertMessageRecords
);

create index IX_AlertRecords_AlertMessageRecordId
    on dbo.AlertRecords (AlertMessageRecordId);

create table dbo.RetrievalRecords
(
    Id           uniqueidentifier not null,
    AttemptedAt  datetimeoffset   not null,
    IsSuccess    bit              not null,
    CurrentCount int,
    TotalCount   bigint,
    ErrorMessage nvarchar(4000),
    constraint PK_RetrievalRecords
        primary key (Id)
);

