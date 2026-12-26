import type { AxiosInstance } from "axios"
import { EntityServiceBase, liftDates, type IConfig } from "@regira/modules/vue/entities"
import Entity from "./Entity"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // IDEMPOTENT - runs inside computeds (fromPool, FormModalButton.modalTitle): every conversion is guarded.
    override toEntity(item: object): Entity {
        const e = item instanceof Entity ? item : Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        return liftDates(e, "publishedAt")
    }
}

export default EntityService
