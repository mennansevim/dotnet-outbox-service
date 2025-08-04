--CHANGE NAMES ACCORDINGLY

-- auto-generated definition
create table dbo.B2bOutbox
(
    Id            bigint identity
        primary key
        with (fillfactor = 80),
    EventId       nvarchar(200)  not null,
    Body          ntext          not null,
    Exchange      nvarchar(1000) not null,
    StatusId      tinyint        not null,
    PickedDate    datetime2,
    DeliveredDate datetime2,
    DeliveryCount tinyint,
    CreatedBy     nvarchar(200),
    CreatedDate   datetime2(3),
    BrokerTypeId  bigint,
    Header        nvarchar(max)
)
    go

create index NCIX_B2b_Outbox_StatusId_PickedDate
    on dbo.B2bOutbox (StatusId, PickedDate)
    with (fillfactor = 80)
go

create index NCIX_B2b_Outbox_Exchange_EventId
    on dbo.B2bOutbox (Exchange, EventId)
    with (fillfactor = 80)
go