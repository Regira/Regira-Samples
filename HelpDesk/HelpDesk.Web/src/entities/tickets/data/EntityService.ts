import type { AxiosInstance } from "axios"
import { EntityServiceBase, liftDates, type IConfig } from "@regira/modules/vue/entities"
import Entity, { type TicketComment } from "./Entity"
import EntityAttachment from "../../entity-attachments/data/Entity"
import { insertWithAttachments, updateWithAttachments } from "../../entity-attachments/data/functions"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // Files are staged in memory until the owner has an id, so both write paths flush them.
    override async insert(item: Entity): Promise<Entity | undefined> {
        return await insertWithAttachments(this.config.api, item, () => super.insert(item), (saved) => super.update(saved))
    }
    override async update(item: Entity): Promise<Entity | undefined> {
        return await updateWithAttachments(this.config.api, item, () => super.update(item))
    }

    /** POST tickets/{id}/comments — the conversation's only write path; the author is the signed-in user. */
    async addComment(ticketId: number, body: string, isInternal: boolean): Promise<TicketComment> {
        const { data } = await this.axios.post(`${this.config.api}/${ticketId}/comments`, { body, isInternal })
        return liftDates(data.item as TicketComment, "created")
    }

    // Idempotent: every conversion is guarded (it runs inside computeds).
    override toEntity(item: object): Entity {
        const e = item instanceof Entity ? item : Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        liftDates(e, "dueDate", "closedAt", "firstResponseAt")
        e.comments?.forEach((c) => liftDates(c, "created"))
        if (e.attachments?.some((r) => !(r instanceof EntityAttachment))) e.attachments = e.attachments.map((r) => EntityAttachment.create(r))
        return e
    }
}

export default EntityService
